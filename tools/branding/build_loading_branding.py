"""Rebuild the private loading movie using the installed, user-selected stamp.

No licensed artwork, video, or RAD executables belong in Git. Supply FFmpeg and
the official RAD Video Tools separately: https://www.radgametools.com/bnkdown.htm
This tool stages an asset; it never writes into the game installation.
"""
import argparse
import hashlib
import json
import pathlib
import subprocess

ORIGINAL = "d5bfb1f25794d2dc94b80accbd717d1c7261d87355b65e143d94c9f7e126d8dc"
STAMP = "bed0c75dbfcbb41ca4e6c7dbfc52538adfecb7e59b6f177520f9c676f1a149af"


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--original", type=pathlib.Path, required=True)
    parser.add_argument("--stamp", type=pathlib.Path, required=True)
    parser.add_argument("--ffmpeg", type=pathlib.Path, required=True)
    parser.add_argument("--radtools", type=pathlib.Path, required=True)
    parser.add_argument("--output-directory", type=pathlib.Path, required=True)
    args = parser.parse_args()
    for path, expected in [(args.original, ORIGINAL), (args.stamp, STAMP)]:
        if digest(path) != expected:
            raise SystemExit(f"Unsupported input SHA-256: {path}")
    output = args.output_directory.resolve()
    output.mkdir(parents=True, exist_ok=True)
    avi = output / "stamped-raw.avi"
    movie = output / "loading_screen_final.bik"
    if movie.resolve() == args.original.resolve():
        raise SystemExit("Output must be separate from the original movie")
    # Native menu placement translated by the logo's displacement onto the
    # loading canvas. Preserve its 438x146 footprint and -4-degree rotation.
    graph = (
        "[1:v]scale=438:146,format=rgba,"
        "rotate=-4*PI/180:ow=rotw(-4*PI/180):oh=roth(-4*PI/180):c=none[stamp];"
        "[0:v][stamp]overlay=x=458-(overlay_w-438)/2:"
        "y=392-(overlay_h-146)/2:format=auto"
    )
    subprocess.run([str(args.ffmpeg.resolve()), "-hide_banner", "-loglevel", "error",
                    "-i", str(args.original.resolve()), "-i", str(args.stamp.resolve()),
                    "-filter_complex", graph, "-an", "-c:v", "rawvideo",
                    "-pix_fmt", "bgr24", "-y", str(avi)], check=True)
    # Binkc selects Bink 1, compatible with the game's existing BIKi decoder.
    # Its quality switch differs from Bink 2: specify a byte rate, not /q.
    subprocess.run([str(args.radtools.resolve()), "binkc", str(avi), str(movie),
                    "/d1500000", "/f30", "/o", "/#"],
                   cwd=args.radtools.resolve().parent, check=True,
                   creationflags=subprocess.CREATE_NO_WINDOW)
    if not movie.is_file() or movie.read_bytes()[:4] != b"BIKi":
        raise SystemExit("Encoder did not produce the supported Bink 1 format")
    subprocess.run([str(args.ffmpeg.resolve()), "-hide_banner", "-loglevel", "error",
                    "-i", str(movie), "-f", "null", "-"], check=True)
    subprocess.run([str(args.ffmpeg.resolve()), "-hide_banner", "-loglevel", "error",
                    "-i", str(movie), "-frames:v", "1", "-y",
                    str(output / "loading-stamped.png")], check=True)
    receipt = {"originalSha256": ORIGINAL, "stampSha256": STAMP,
               "movieSha256": digest(movie), "placement": [458, 392, 438, 146, -4],
               "ffmpegDecodePassed": True, "inGameObserved": False}
    (output / "build.json").write_text(json.dumps(receipt, indent=2) + "\n")
    avi.unlink()
    print(json.dumps(receipt, indent=2))


if __name__ == "__main__":
    main()
