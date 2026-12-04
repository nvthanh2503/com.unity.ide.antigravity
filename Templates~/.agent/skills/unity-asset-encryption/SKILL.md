---
name: unity-asset-encryption
description: ON-DEMAND ONLY (explicit user request required — default development uses plain JSON & standard Spine assets). Canonical Studio guide for encrypting Unity Level JSONs (GZip + AES-256-CBC -> Resources/EncryptedLevels/*.bytes) and Spine 2D assets (.json + .atlas.txt + .png -> TSP1/TSM1 AES-256-CBC + GZip + per-entry SHA-256 IV + 4-byte scrambled prefix -> Resources/EncryptedSpines/*.bytes) with runtime RAM-only reconstruction, shader-stripping protection, and zero plaintext leakage into APK/AAB builds (based on arrowpuzzle).
---

# Unity Asset Encryption (Level JSON & Spine 2D Vault) — Canonical Studio Skill

## 1. When to Activate This Skill (EXPLICIT USER REQUEST ONLY)
> [!IMPORTANT]
> **DO NOT encrypt automatically during normal game development!**
> - By default, every Unity project **MUST use plain `.json` level files** and standard unencrypted Spine assets during normal development, prototyping, and balancing for fast iteration and debugging.
> - Activate this skill **ONLY when the user / Studio Director explicitly asks** to encrypt/protect Level JSONs or Spine 2D assets (typically during pre-release hardening).

Activate ONLY upon explicit user request for:
1. Encrypting **Level JSON loading** (`[Prefix]LevelDataLoader` / `[Prefix]LevelManagement`) so level designs cannot be trivially ripped from `.apk` / `.aab` / `.xapk` via AssetRipper or AssetStudio.
2. Protecting **Spine 2D character/enemy/boss/prop assets** (`.json`, `.atlas.txt`, `.png` textures) so art assets are never stored as raw readable textures or JSON inside the final Android/iOS build.
3. Executing a requested **Pre-Release Asset Encryption / Security Audit**.

---

## 2. Mandatory Security & Anti-Ripping Rules (Zero Plaintext Leakage)

1. **Unique Per-Project Key & IV (NEVER Reuse Keys Across Games):**
   - Every Unity project **MUST** generate its own unique 32-byte AES-256 Master Key and IV/Seed. **NEVER** copy-paste literal key strings from `arrowpuzzle` or another project.
   - **Obfuscate Key Material Against `strings` Scans on `libil2cpp.so`:** Store keys either as XOR-masked `byte[32]` decoded at runtime (`_obfKey[i] ^ KeyXorMask ^ (i * 7 & 0xFF)`) or multi-part runtime reconstruction — never as a single contiguous plaintext string literal.
2. **Zero Plaintext Assets in `Resources/` or `StreamingAssets/` or Scene References:**
   - Raw source files (`Assets/_Game/Levels/level_*.json`, `Assets/_Game/Spine/.../*.png`, `*.json`, `*.atlas.txt`) **MUST** stay **outside** `Resources/` and `StreamingAssets/`.
   - **Disconnect Direct Scene/Prefab References:** Never keep direct Inspector references to raw `TextAsset` level JSONs or raw `SkeletonDataAsset`s on active Scenes/Prefabs once encrypted! Unity automatically strips unreferenced raw source files from the final `.aab`/`.apk`, packaging **only** `Resources/EncryptedLevels/*.bytes` and `Resources/EncryptedSpines/*.bytes`.
3. **Zero Plaintext Disk Writes at Runtime:**
   - All decryption and decompression happen **100% in RAM** (`MemoryStream`). Never write decrypted JSON or PNG files to `Application.persistentDataPath` or temp files.

---

## 3. Level JSON Vault (`[Prefix]LevelCrypto.cs` + `[Prefix]LevelEncryptTool.cs`)

### Pipeline
```text
Editor:  Assets/_Game/Levels/level_*.json
           -> UTF-8 bytes
           -> GZipStream (CompressionLevel.Optimal)
           -> AES-256-CBC (PKCS7)
           -> Assets/_Game/Resources/EncryptedLevels/level_01.bytes ... level_NN.bytes

Runtime: Resources.Load<TextAsset>("EncryptedLevels/level_01")
           -> AES-256-CBC Decrypt
           -> Auto-detect GZip magic bytes (0x1F, 0x8B) & Decompress
           -> UTF-8 JSON -> Parse Level Data
           -> Resources.UnloadAsset(asset)
```

### Mandatory Requirements
- **Runtime Class (`Assets/_Game/Scripts/Core/[Prefix]LevelCrypto.cs`):**
  - Provides `LoadLevel(int levelIndex)` (tries zero-padded `D2`/`D3` first, then unpadded fallback), `DecryptAndParse(byte[] encryptedBytes)`, and `AesDecrypt(byte[] cipherBytes)` with auto GZip magic detection (`plainBytes[0] == 0x1F && plainBytes[1] == 0x8B`).
  - Always unload the raw `TextAsset` after decrypting (`Resources.UnloadAsset(asset)`) to prevent RAM bloat across long sessions.
- **Editor Tool (`Assets/_Game/Editor/[Prefix]LevelEncryptTool.cs`, wrapped in `#if UNITY_EDITOR`):**
  - `[MenuItem("<GameName>/Security/Encrypt Level JSONs")]`: Batch encrypts all source `level_*.json` into `Resources/EncryptedLevels/*.bytes` and calls `AssetDatabase.Refresh()`.
  - `[MenuItem("<GameName>/Security/Verify Encrypted Levels")]`: Round-trip decrypts 100% of `.bytes` files and validates JSON schema integrity before reporting pass/fail counts.

---

## 4. Spine 2D Vault (`[Prefix]SpineCrypto.cs` + `[Prefix]SpineEncryptTool.cs`)

*(Apply whenever the project uses `Spine.Unity` — guard with `#if SPINE_UNITY` if Spine runtime is optional.)*

### Binary Container & Encryption Format (`TSP1` & `TSM1`)
1. **Per-Character Binary Container (`TSP1` — Magic `0x31505354`):**
   - `int32 magic` (`0x31505354`)
   - `string assetName` (UTF-8 length-prefixed `ushort`)
   - `float scale` (default `0.01f`)
   - `byte flags` (`bit 0 = isBoss/special`, `bit 1 = hasAdditiveBlendMode`, `bit 2 = hasScreenBlendMode`)
   - `int32 jsonLen` + `byte[] skeletonJsonBytes`
   - `int32 atlasLen` + `byte[] atlasTxtBytes`
   - `byte pageCount` + for each page (matching `.atlas.txt` order): `string pageFileName`, `int32 pngLen`, `byte[] pngBytes`
2. **Encryption Wrapper (`CompressAndEncrypt(byte[] plainBytes, int entryIndex)`):**
   - `GZipStream` (`Optimal`) $\rightarrow$ `AES-256-CBC` (`PKCS7`) using:
     - **XOR-obfuscated 32-byte Master Key** (`GetMasterKey()`)
     - **Per-entry 16-byte IV** derived via `SHA256(projectSeed + entryIndex)` (`DeriveIV(entryIndex)`) so identical headers never produce identical ciphertext blocks
   - Prepend **4-byte scrambled salt prefix** (`0x91C35EA7u ^ ((entryIndex + 17) * 0x45D9F3Bu)`) to break automated file-signature scanners.
3. **Encrypted Catalog Manifest (`Resources/EncryptedSpines/sp_manifest.bytes`, Magic `"TSM1"` `0x314D5354`):**
   - Encrypts the catalog (`index`, `resourceCode` `"sp_000"`, `assetName`, category/flags) with `entryIndex = -1`.

### Runtime Reconstruction & Critical Android/iOS Safeguards
1. **Shader Stripping Prevention (`Resources/EncryptedSpines/Shaders/`):**
   - On Android/iOS builds, `Shader.Find("Spine/Sprite/Unlit")` returns `null` if Unity strips unreferenced shaders!
   - The Editor Encrypt Tool **MUST** generate and save 3 permanent template materials inside `Resources/EncryptedSpines/Shaders/` (and assign them via `[SerializeField]` onto the manager/Scene):
     - `SpineBaseTemplate.mat` (`Spine/Sprite/Unlit` with `_ALPHAPREMULTIPLY_VERTEX_ONLY`, `_StraightAlphaInput = 1`, `_SrcBlend = 1`, `_DstBlend = 10`, `_ZWrite = 0`, `_Cull = 0`, `renderQueue = 3000`)
     - `SpineAdditiveTemplate.mat` (`Spine/Blend Modes/Skeleton PMA Additive`, `_STRAIGHT_ALPHA_INPUT`)
     - `SpineScreenTemplate.mat` (`Spine/Blend Modes/Skeleton PMA Screen`, `_STRAIGHT_ALPHA_INPUT`)
2. **RAM Optimization & Straight Alpha Reconstruction:**
   - Decode each PNG page via `new Texture2D(2, 2, TextureFormat.RGBA32, false, false)` + `ImageConversion.LoadImage(tex, pngBytes, markNonReadable: true)` (`markNonReadable = true` immediately frees the CPU-side copy!).
   - Build `SpineAtlasAsset.CreateRuntimeInstance(atlasTextAsset, pageMaterials, true)` $\rightarrow$ `SkeletonDataAsset.CreateRuntimeInstance(jsonTextAsset, atlasArray, false, scale)` $\rightarrow$ configure `blendModeMaterials` if Additive/Screen flags are set $\rightarrow$ call `runtimeSkeletonAsset.GetSkeletonData(true)`.
   - Cache reconstructed `SkeletonDataAsset` in `_runtimeCache` (`Dictionary<int, SkeletonDataAsset>`) and immediately call `Resources.UnloadAsset(encAsset)` on the `.bytes` `TextAsset`.
3. **Editor Verification Menu:**
   - `[MenuItem("<GameName>/Security/Encrypt Spine Assets")]`: Encrypts all Spine assets, writes `sp_manifest.bytes`, creates Shader Template materials, and automatically clears direct raw `SkeletonDataAsset` references on Scene managers.
   - `[MenuItem("<GameName>/Security/Verify Encrypted Spines")]`: Decrypts 100% of `.bytes` entries in Editor, verifies `GetSkeletonData(true).Animations.Count > 0` for every single asset, and reports pass/fail counts.
