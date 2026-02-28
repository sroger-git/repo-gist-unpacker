# repo-gist-unpacker

Standalone unpack utility for bundles produced by `repo-gist-bundler`.

Use this when Party B should only have reconstruction capabilities, without the full pack/create-gist toolchain.

## What This Tool Does

- `unpack`: reconstructs from a local bundle directory that contains:
  - `BUNDLE_INDEX.json`
  - `REPO_BUNDLE.tar.gz.b64` or `REPO_BUNDLE.zip.b64`
  - or chunked files `REPO_BUNDLE.part001.b64`, `REPO_BUNDLE.part002.b64`, ...
- `reconstruct`: clones a gist repo, then runs the same unpack logic.

## Build

```bash
dotnet build
```

## Usage

```bash
dotnet run --project src/repo-gist-unpacker -- --help
```

Bash examples:

```bash
dotnet run --project src/repo-gist-unpacker -- unpack \
  --bundle-dir ./bundle \
  --target ./reconstructed
```

```bash
dotnet run --project src/repo-gist-unpacker -- reconstruct \
  --gist <gist_id_or_url> \
  --target ./reconstructed
```

PowerShell examples:

```powershell
dotnet run --project src/repo-gist-unpacker -- unpack `
  --bundle-dir .\bundle `
  --target .\reconstructed
```

```powershell
dotnet run --project src/repo-gist-unpacker -- reconstruct `
  --gist <gist_id_or_url> `
  --target .\reconstructed
```

## Party A / Party B First-Time Flow

1. Party A (with `repo-gist-bundler`) runs:
   - `pack`
   - `create-gist`
2. Party B clones this repo (`repo-gist-unpacker`).
3. Party B runs one command:
   - `reconstruct --gist <gist_id_or_url> --target <folder>`

That keeps Party B scoped to unpack-only responsibilities.

## Security

- `repo-gist-unpacker` never handles GitHub tokens.
- Secret gist links are still sensitive share-by-link URLs.

## License

MIT
