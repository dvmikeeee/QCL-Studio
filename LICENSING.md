# Licensing options

ModelViewerNative is **your own original application code**. Game assets read by the viewer (Quake Champions / Quake Live models, textures, animations) remain the property of their respective rights holders and are **not** covered by any license for this application and must not be redistributed with it.

Below are common licensing options for your application. The repository currently ships with **MIT** as a permissive default; you can switch before/after publishing by replacing `LICENSE`, the copyright line, and the `AppLicense` constant in `src/ModelViewerNative.cs`.

## 1. MIT (current default)

- Very permissive, OSI-approved, short and familiar.
- Allows commercial use, modification, redistribution and closed-source forks, requiring attribution and license notice.
- Best for maximum adoption, modding community use and portfolio visibility.

## 2. Apache License 2.0

- Permissive like MIT, but with an explicit patent grant and patent-litigation termination clause.
- Requires NOTICE/changed-file notices.
- Best if you want corporate-friendly adoption plus patent protection.

## 3. GNU GPL v3.0

- Copyleft: anyone distributing modified versions must release their source under GPLv3.
- Strong protection against closed-source forks; good for community projects that must stay open.
- Note: GPL applies to the application code, not to proprietary game assets.

## 4. GNU LGPL v3.0

- Weaker copyleft for the app; allows linking from proprietary software if relinking/relinking rights are honored.
- More complex for a standalone WinForms app; usually chosen for libraries rather than apps.

## 5. Dual licensing (e.g., GPLv3 + commercial)

- Release open source under GPLv3, and sell a separate commercial/closed-source license.
- Requires clear copyright ownership and a contributor license agreement if outside contributions are accepted.

## 6. Source-available / non-commercial

- e.g., PolyForm Noncommercial or a custom license:
  - Free for personal/modding/non-commercial use; commercial use requires permission.
  - Not OSI open source; may reduce adoption and package-manager inclusion.

## 7. Proprietary / All rights reserved

- Publish only binaries or source-available preview without an open-source license.
- Maximum control, but users cannot legally fork/redistribute, and GitHub users cannot freely reuse the code.

## Recommendation

For a community tool like ModelViewerNative, **MIT** (current) or **Apache-2.0** gives the best adoption; if you want forks to stay open, choose **GPL-3.0**. Regardless of license, keep the legal notice in `README.md` and never commit game assets or extracted game data to the repository.
