# BlackHpNumbers (BAPBAP)

Mod para MelonLoader que mostra **números de vida em preto** (com contorno branco opcional) acima da barra de HP dos jogadores/bots. Substitui o antigo `BAPBAPHpNumbers` (o `INSTALAR.bat` do pacote remove o `BAPBAPHpNumbers.dll`, se existir).

> Módulo da barra de HP de `BAPBAPModpack.dll`.

## Arquivos

| Arquivo | Função |
|---|---|
| `BlackHpNumbersMod.cs` | Entrada do mod (`MelonMod`): encontra as barras de HP, cria os textos TMP e reposiciona barra/nome conforme o layout. |
| `BlackHpConfig.cs` | Leitura/criação do `UserData\BlackHpNumbers.json` e parse de cores hex. |
| [`BAPBAPModpack.csproj`](../BAPBAPModpack/BAPBAPModpack.csproj) | Projeto net6.0; referências em `$(BapbapDir)\MelonLoader\net6` e `Il2CppAssemblies`. |

Saída do build: `src\BAPBAPModpack\bin\Release\net6.0\BAPBAPModpack.dll`. O config é lido de `<pasta do jogo>\UserData\BlackHpNumbers.json` (relativo à pasta do executável do jogo).

## Layout

Ordem de baixo para cima, relativa à barra de HP:

| `layout` | Ordem |
|---|---|
| `bar-hp-name` (padrão) | barra → número de vida → nome |
| `bar-name-hp` | barra → nome → número de vida |

## Configuração — `UserData\BlackHpNumbers.json`

O arquivo é criado com os valores padrão na primeira execução (o pacote já traz uma cópia pronta):

```json
{
  "layout": "bar-hp-name",
  "format": "HpOverMax",
  "textColor": "#000000",
  "shieldColor": "#002B80",
  "outlineColor": "#FFFFFF",
  "outlineEnabled": true,
  "outlineThickness": 0.8,
  "fontSize": 11,
  "hpOffsetY": -12,
  "nameLiftY": 15,
  "shieldStyle": "brackets",
  "showShield": true,
  "showForAllBars": true,
  "hideWhenBarHidden": true
}
```

| Campo | Padrão | Efeito |
|---|---|---|
| `layout` | `bar-hp-name` | Ordem dos elementos: `bar-hp-name` ou `bar-name-hp`. |
| `format` | `HpOverMax` | `HpOverMax` = `1200/1500`; `HpOnly` = `1200`; `HpAndPercent` = `1200 (80%)`. |
| `textColor` | `#000000` | Cor do número de vida (hex `#RRGGBB`). |
| `shieldColor` | `#002B80` | Cor do número de escudo. |
| `outlineColor` | `#FFFFFF` | Cor do contorno. |
| `outlineEnabled` | `true` | Liga/desliga o contorno (halo) atrás do texto. |
| `outlineThickness` | `0.8` | Espessura/força do contorno. |
| `fontSize` | `11` | Tamanho da fonte dos números. |
| `hpOffsetY` | `-12` | Deslocamento vertical do número de HP em relação à barra. |
| `nameLiftY` | `15` | Quanto o nome do jogador é levantado para abrir espaço para o número. |
| `shieldStyle` | `brackets` | Como o escudo aparece: `brackets` = `[300]`, `parens` = `(300)`, `plus` = `+300`. |
| `showShield` | `true` | Mostra o valor de escudo quando houver. |
| `showForAllBars` | `true` | Mostra os números em todas as barras (jogadores e bots), não só na do jogador local. |
| `hideWhenBarHidden` | `true` | Esconde os números quando a barra de HP está oculta. |

Edite com o jogo fechado; as mudanças valem ao reiniciar o jogo.

## Compilar

Requer .NET SDK 8 (o projeto compila para `net6.0`) e o BAPBAP instalado com MelonLoader.

```powershell
# a partir da raiz do repositorio (ajuste BapbapDir se o jogo estiver em outro lugar)
dotnet build src\BAPBAPModpack\BAPBAPModpack.csproj -c Release -p:BapbapDir="C:\Program Files (x86)\Steam\steamapps\common\BAPBAP"

# instalar manualmente no jogo (feche o BAPBAP antes)
Copy-Item "src\BAPBAPModpack\bin\Release\net6.0\BAPBAPModpack.dll" "C:\Program Files (x86)\Steam\steamapps\common\BAPBAP\Mods\BAPBAPModpack.dll" -Force
```

## Observações

- Não use junto com o antigo `BAPBAPHpNumbers.dll` (os dois desenham números na mesma barra e ficam sobrepostos).
- Se o jogo atualizar e as barras de HP mudarem de hierarquia, o mod pode precisar de ajuste nos nomes de objetos procurados em `BlackHpNumbersMod.cs`.
