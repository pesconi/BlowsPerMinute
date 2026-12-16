# Relatório de economia (L.6)

Gerado pelo teste `EconomyReportIsWritten` (`Assets/BlowsPerMinute/Tests/EconomyReport.cs`); valores esperados, sem sorteio. O jogador limpa a escada de 18 lutas na ordem (uma derrota repete a luta), depois repete a última luta; compra sempre o item mais barato que ainda não tem, assim que as moedas cobrem. Cada luta tem 40 golpes. Preços: faixas e chapéus em `ShopCatalog`; moedas em `FightReward`.

Moedas por luta (esperadas) por nível da luta:

| Jogador | nível 1 | nível 2 | nível 3 |
|---|---|---|---|
| Iniciante (decisão, 1 estrela, 15% perfeitas, 30% de derrotas) | 22.8 | 27.7 | 33.3 |
| Regular (decisão, 2 estrelas, 40% perfeitas, 10% de derrotas) | 37.5 | 46.5 | 55.5 |
| Craque (nocaute, 3 estrelas, 80% perfeitas, 0% de derrotas) | 54.0 | 67.0 | 81.0 |

## Iniciante (decisão, 1 estrela, 15% perfeitas, 30% de derrotas)

Escada limpa na luta 26.

| Compra | Preço | Lutas até comprar |
|---|---|---|
| Faixa VERMELHA | 80 | 4 |
| Faixa AMARELA | 120 | 9 |
| Chapéu COZINHEIRO | 150 | 15 |
| Faixa ROXA | 160 | 20 |
| Faixa LARANJA | 200 | 26 |
| Chapéu BONÉ | 200 | 32 |
| Chapéu PALHA | 250 | 40 |
| Faixa BRANCA | 260 | 48 |
| Chapéu CAPACETE DE OBRA | 300 | 57 |
| Chapéu MINEIRO | 350 | 67 |
| Chapéu BOMBEIRO | 400 | 79 |
| Chapéu PILOTO | 500 | 94 |

## Regular (decisão, 2 estrelas, 40% perfeitas, 10% de derrotas)

Escada limpa na luta 21.

| Compra | Preço | Lutas até comprar |
|---|---|---|
| Faixa VERMELHA | 80 | 3 |
| Faixa AMARELA | 120 | 5 |
| Chapéu COZINHEIRO | 150 | 9 |
| Faixa ROXA | 160 | 13 |
| Faixa LARANJA | 200 | 17 |
| Chapéu BONÉ | 200 | 20 |
| Chapéu PALHA | 250 | 25 |
| Faixa BRANCA | 260 | 30 |
| Chapéu CAPACETE DE OBRA | 300 | 35 |
| Chapéu MINEIRO | 350 | 41 |
| Chapéu BOMBEIRO | 400 | 49 |
| Chapéu PILOTO | 500 | 58 |

## Craque (nocaute, 3 estrelas, 80% perfeitas, 0% de derrotas)

Escada limpa na luta 18.

| Compra | Preço | Lutas até comprar |
|---|---|---|
| Faixa VERMELHA | 80 | 2 |
| Faixa AMARELA | 120 | 4 |
| Chapéu COZINHEIRO | 150 | 6 |
| Faixa ROXA | 160 | 9 |
| Faixa LARANJA | 200 | 12 |
| Chapéu BONÉ | 200 | 15 |
| Chapéu PALHA | 250 | 18 |
| Faixa BRANCA | 260 | 21 |
| Chapéu CAPACETE DE OBRA | 300 | 25 |
| Chapéu MINEIRO | 350 | 29 |
| Chapéu BOMBEIRO | 400 | 34 |
| Chapéu PILOTO | 500 | 40 |

Tudo à venda custa 2970 moedas.
