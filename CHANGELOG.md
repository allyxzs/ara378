# Changelog

## 1.0.0 — 2026-12-13

- Lançamento do ARA 378: transporte ótimo em Visual Basic (.NET 8,
  zero pacotes NuGet), com identidade de mapa de metrô da cidade
  fictícia Vila do Transporte.
- Problema clássico de transporte: canto noroeste (custo 755) e
  MODI com potenciais e pivôs em ciclo (ótimo 635 em 3 pivôs),
  incluindo destino fictício para oferta maior que a demanda.
- Dualidade e preços-sombra u = (0, 3, 3), v = (6, 6, 10, 2), com
  folga complementar e objetivo dual igual ao primal.
- Distância de Wasserstein discreta 1D: W1 pela integral de |F - G|
  (1,2 no exemplo), W2 pelos quantis (W2² = 1,6), interpolação de
  deslocamento (geodésica), Earth mover's distance e baricentro de
  Wasserstein.
- Algoritmo de Sinkhorn (regularização entrópica) e o limite
  eps -> 0; atribuição ótima pelo algoritmo húngaro (13 minutos).
- CLI com comandos, demo determinística, logo/gráfico SVG e página
  gerados pelo núcleo, API JSON e servidor HttpListener em Visual
  Basic só em 127.0.0.1:3780 (200/400/404/405).
