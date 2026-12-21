# Paths and privacy (contributors)

## Do not commit

| Artifact | Why |
|----------|-----|
| `**/bin/`, `**/obj/` | Build outputs often embed **absolute home paths** |
| `.env`, keys, `credentials.json` | Secrets |
| IDE workspace files with local paths | Machine-specific |

These are covered by **`.gitignore`**.

## Conventions

- Prefer repo-relative paths and `Path.GetFullPath` / `AppContext.BaseDirectory` over hardcoded `/Users/…` or `C:\Users\…`.
- Docs use placeholders like `/path/to/SastrugiUI`, not real home directories.
- Design mockups under `docs/design/` should not embed GPS or home-path EXIF; re-export if needed.
- Public brand links (GitHub org/user pages) are fine; do not commit personal emails, phone numbers, or private URLs.

## Before pushing

```bash
./tools/check-paths-privacy.sh
git status
```

The checker scans **tracked and untracked** source/config/docs (and image path strings) for `/Users/`, `/home/…/`, and naive secret patterns.
