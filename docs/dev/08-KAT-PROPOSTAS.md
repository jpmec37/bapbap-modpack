# Kat — ajustes e propostas

A Kat tem cinco augments ativos (`58`, `59`, `60`, `61`, `400`) e nenhum vaulted próprio no catálogo do BAPBAP 0.1.2. [Catálogo](../AUGMENTS.md#kat-charid-13--5-ativos-0-não-ativos-0-ocultos)

## Ajustes implementados para validar

| Augment | Proposta | O que medir |
|---|---|---|
| **M1** | Velocidade e tempo de vida nativos do projétil. | Confirmar acertos em alvos próximos e distantes. O teste com velocidade aumentada apresentou passagem por alvos. |
| **Attack Speed base** | De 1,00 para 1,15 na inicialização da Kat, com o teto nativo de Attack Speed. | Medir o intervalo entre tiros com e sem augments de Attack Speed. |
| **Twin Kittens (`60`)** | Multiplicador de dano de 75% para 80%. | Dano do primeiro cast e do recast separadamente. Confirmar em quais golpes o jogo aplica o multiplicador. |
| **Polymorph Heal (`59`)** | Aumentar em 15% a cura do gato gerado pelo Polymorph, mantendo a quantidade de gatos. | Cura por gato em solo e em dupla. |
| **Hissing Cats (`58`)** | Subir o dano por gato de 20% para 22% da vida máxima da Kat. | Quantos gatos podem atingir o mesmo alvo e quanto o combo rende com Feline Surge. |

Usar **Feline Surge (`61`)**, cujo bônus de poder dos gatos é de 33%, e **Telecat (`400`)** como referência no primeiro teste numérico. Testar um buff por vez para distinguir o efeito de cada mudança.

### Status da validação (2026-12-28)

- **Boot e Gato de Resgate confirmados no `Latest.log` (12:49–12:51):** `SelfTest PASS`, `Ready (59/59 patch classes applied)` e `Ready (6/6 patches applied)`, sem erros nem exceções da Kat. Logs observados: `Balance 58: dano do gato agressivo = 22% do HP máximo.`, `Balance 60: multiplicador de dano = 80%.`, `Attack Speed base 1 -> 1.15 (teto 10).`, `Gato de Resgate disponível só no Training.`, `Gato de Resgate ativado no Training.` e `Gato de Resgate gerou um gato no primeiro acerto.` (duas vezes).
- **Polymorph Heal (`59`) validado no papel, falta o teste em jogo:** o metadump e o ISIL confirmam que o `OnTick` do Polymorph chama `SpawnHealCat` (que grava a ability no hitbox do gato) e que `DoCatHeal(EntityManager, HitboxBase, float, int)` bate com o prefixo. Falta ver o log `[FiveAugments.Kat] Polymorph Heal: cura do gato aumentada em 15%.` ao curar com o gato gerado pelo Polymorph.
- **Ainda sem medição em jogo:** dano/cura dos buffs (`58`, `59`, `60`), intervalo entre tiros do Attack Speed e o E com o Gato de Resgate (dano pela metade, gato só no primeiro acerto, Hissing Cats).

## Protótipo no Training

**Gato de Resgate.** No dropdown de augments da Kat, selecione a opção e clique em adicionar. O projétil do E causa metade do dano e gera um gato no primeiro inimigo atingido, uma vez por tiro. Hissing Cats ainda converte o gato em agressivo. A opção usa estado da sessão local de Training e não ocupa um ID do catálogo. Remova pelo mesmo dropdown. O estado termina na troca de personagem, ao perder a entidade local ou ao sair do modo.

Teste o E com e sem a opção, confira a descrição e tente acertar vários inimigos com o mesmo projétil. Teste também um disparo que erra e a interação com Hissing Cats. O log esperado traz `Gato de Resgate ativado no Training` e uma linha `Gato de Resgate gerou um gato no primeiro acerto` por disparo bem-sucedido. Confirme que o Customize e a seleção em partida privada não oferecem o protótipo.

Para compilar e empacotar com um SDK .NET instalado, use PowerShell 5.1:

```powershell
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$repo = "C:\Users\jpmec\OneDrive\" + [char]0xC1 + "rea de Trabalho\Nova pasta\github\bapbap-modpack"
dotnet build "$repo\src\BAPBAPModpack\BAPBAPModpack.csproj" -c Release
powershell -ExecutionPolicy Bypass -File "$repo\tools\empacotar.ps1" -Version 1.0-beta-kat
```

Com o jogo fechado, extraia o ZIP gerado em `release\` e execute `INSTALAR.bat`. Use o mesmo pacote no host e no cliente para validar os buffs em partida privada. Os logs esperados no boot são `SelfTest PASS`, `Ready (59/59 patch classes applied)` e `Ready (6/6 patches applied)`.

## Propostas guardadas

| Ideia | Carta que pode receber a mecânica | Gatilho, efeito e limite |
|---|---|---|
| **Sete Vidas** | Telecat (`400`) | Ao chegar ao gato com o teleporte do E, a Kat recebe escudo de 8% da vida máxima por 2 s. Uma vez por conjuração do E. |
| **Ronronar em Dupla** | Polymorph Heal (`59`) | Quando o gato gerado pelo Polymorph cura um aliado, a Kat recebe 20% do valor curado. Uma vez por gato. A autocura da Kat segue o efeito normal do gato. |
| **Gato à Espreita** | Hissing Cats (`58`) | O primeiro gato agressivo que acerta um inimigo sob Polymorph causa 25% de dano adicional naquele impacto. Uma vez por aplicação de Polymorph. Testar com o dano base dos gatos em 20%. |

Confirmar o gatilho e o corpo real do método via metadump antes de escrever os patches dessas propostas. Testar primeiro em Training.

Uma sexta carta mantendo os cinco efeitos originais exigiria pesquisar o registro de um ID novo. Pela Receita G, usar `FIVEAUGMENTS_DUMP` e metadump para confirmar como o jogo resolve o ID, ativa o augment e sincroniza a seleção entre host e cliente. [Receita G](04-CRIAR-AUGMENTS.md#receita-g--novo-augment-de-verdade-mecânica-inédita)
