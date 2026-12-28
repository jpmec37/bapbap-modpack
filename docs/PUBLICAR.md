# Como publicar no GitHub

Checklist para subir este repositório e criar a Release da `v1.0-beta-kat` (e das próximas versões).

## 1. Antes de subir

- [ ] `git` instalado e com `user.name` / `user.email` configurados (`git config --global user.name "Seu Nome"` e `git config --global user.email "voce@exemplo.com"`).
- [ ] Conferir a licença MIT e os avisos de terceiros incluídos no pacote.
- [ ] Gerar o zip de release atualizado:

  ```powershell
  powershell -ExecutionPolicy Bypass -File tools\empacotar.ps1 -Version 1.0-beta-kat
  ```

  O zip fica em `release\BAPBAP-Modpack-v1.0-beta-kat.zip` (a pasta `release/` está no `.gitignore`; o zip vai como **asset da Release**, não no commit).

## 2. Criar o repositório e enviar o código

1. No GitHub: **New repository** → nome sugerido `bapbap-modpack` → **não** marque "Add a README", ".gitignore" nem licença (o repositório local já tem).
2. Na pasta do repositório (esta pasta):

   ```powershell
   git init -b main
   git add -A
   git commit -m "v1.0-beta-kat: BAPBAPModpack unificado + ajustes da Kat"
   git remote add origin https://github.com/<SEU-USUARIO>/bapbap-modpack.git
   git push -u origin main
   ```

## 3. Criar a Release com o zip

1. No GitHub: **Releases** → **Draft a new release**.
2. **Choose a tag:** digite `v1.0-beta-kat` → *Create new tag on publish*.
3. **Title:** `BAPBAP Modpack v1.0-beta-kat`.
4. **Describe:** cole o conteúdo das seções `[1.0-beta-kat]` e `[1.0.0-beta]` do `CHANGELOG.md`.
5. **Attach binaries:** arraste `release\BAPBAP-Modpack-v1.0-beta-kat.zip`.
6. Marque **Set as a pre-release** (é uma beta) e clique em **Publish release**.

O link do zip para mandar aos amigos fica em `Releases` → `BAPBAP-Modpack-v1.0-beta-kat.zip`.

## 4. Próximas versões

1. Atualize o código.
2. Suba a versão em:
   - `src/BAPBAPModpack/BAPBAPModpackMod.cs` → `[assembly: MelonInfo(..., "1.0.0-beta", ...)]`
   - `installer/LEIA-ME.txt` (cabeçalho e "NOVIDADES DA ...")
   - `installer/INSTALAR.bat` (cabeçalho com a versão)
   - `CHANGELOG.md`
3. Rode `tools\empacotar.ps1 -Version X.Y`.
4. `git add -A && git commit -m "vX.Y"`, crie a tag (`git tag vX.Y && git push --tags`) e publique a Release com o zip novo.

## 5. O que NÃO vai para o git

- `release/` (zips) — vão como asset da Release.
- `bin/`, `obj/`, `.vs/` (`gitignore`).
- Os binários do MelonLoader (`version.dll`, `files\MelonLoader\...`) não ficam no repositório: o `empacotar.ps1` copia da instalação local do jogo (o pacote final continua com eles).
