#!/bin/sh
# testes.sh — harness do ARA 378 (sh puro, sem framework).
# Cada verificação roda o binário Visual Basic e confere um trecho
# exato da saída (âncoras numéricas conferidas antes em Python).
# Sai com 0 se tudo passar, 1 se algo falhar.
set -u
DIR=$(CDPATH= cd -- "$(dirname -- "$0")/.." && pwd)
cd "$DIR" || exit 1
BIN=./bin/ara378
TOTAL=0
FALHAS=0

confere() {
  nome=$1; trecho=$2; shift 2
  TOTAL=$((TOTAL + 1))
  saida=$("$@" 2>/dev/null)
  codigo=$?
  if [ "$codigo" -ne 0 ]; then
    echo "FALHOU: $nome (código $codigo)"
    FALHAS=$((FALHAS + 1))
    return
  fi
  case "$saida" in
    *"$trecho"*) ;;
    *)
      echo "FALHOU: $nome (não achei: $trecho)"
      FALHAS=$((FALHAS + 1))
      ;;
  esac
}

confere_codigo() {
  nome=$1; esperado=$2; shift 2
  TOTAL=$((TOTAL + 1))
  "$@" >/dev/null 2>&1
  codigo=$?
  if [ "$codigo" -ne "$esperado" ]; then
    echo "FALHOU: $nome (código $codigo, esperado $esperado)"
    FALHAS=$((FALHAS + 1))
  fi
}

# versão e demo
confere "versão" "ARA 378 1.0.0" $BIN --version
TOTAL=$((TOTAL + 1))
if [ "$($BIN demo)" != "$($BIN demo)" ]; then
  echo "FALHOU: demo determinística"
  FALHAS=$((FALHAS + 1))
fi
confere "demo título" "Transporte ótimo em Visual Basic" $BIN demo
confere "demo slogan" "A terra se move pelo menor custo" $BIN demo
confere "demo canto noroeste" "o canto noroeste custa 755" $BIN demo
confere "demo ótimo" "plano ótimo em 3 pivôs: custo 635" $BIN demo
confere "demo rota norte" "Pátio Norte -> Universidade 15, Hospital 5" $BIN demo
confere "demo rota leste" "Pátio Leste -> Mercado 15, Hospital 15" $BIN demo
confere "demo rota sul" "Pátio Sul -> Universidade 10, Parque 15" $BIN demo
confere "demo dual" "objetivo dual = 165 + 470 = 635" $BIN demo
confere "demo W1" "W1 = 1,2" $BIN demo
confere "demo W2" "W2 = 1,264911" $BIN demo
confere "demo geodésica" "W2 = 0,632456 de mu" $BIN demo
confere "demo sinkhorn" "diagonal 0,440399" $BIN demo
confere "demo sinkhorn custo" "custo 0,119203" $BIN demo
confere "demo húngara" "custo mínimo 13 minutos" $BIN demo
confere "demo baricentro" "é 0,5@1 + 0,5@5" $BIN demo

# transporte
confere "transporte título" "75 vagões" $BIN transporte
confere "transporte NW" "Canto noroeste (northwest corner): custo 755" $BIN transporte
confere "transporte MODI" "3 pivôs, custo ótimo 635" $BIN transporte
confere "transporte economia" "Economia contra o canto noroeste: 120 (15,9%)" $BIN transporte
confere "transporte fictício" "destino fictício de custo zero, que recebe 10 vagões" $BIN transporte
confere "transporte fictício custo" "o custo ótimo do resto é 165" $BIN transporte

# dualidade
confere "dual u" "u = (0, 3, 3)" $BIN dualidade
confere "dual v" "v = (6, 6, 10, 2)" $BIN dualidade
confere "dual folga" "folga complementar" $BIN dualidade
confere "dual objetivo" "165 + 470 = 635 = custo primal 635" $BIN dualidade

# wasserstein
confere "W1 exato" "W1(mu, nu)  = 1,200000" $BIN wasserstein
confere "W2 exato" "W2(mu, nu)  = 1,264911" $BIN wasserstein
confere "W2 quadrado" "W2^2 = 1,600000" $BIN wasserstein
confere "W1 quantis confere" "W1 pela fórmula dos quantis confere: 1,200000" $BIN wasserstein
confere "delta" "delta_0 contra delta_3: W1 = W2 = 3" $BIN wasserstein
confere "divisão Monge" "é Kantorovich, não Monge" $BIN wasserstein
confere "geodésica ponto" "mu_0,5 = 0,5@0,5 + 0,1@1,5 + 0,2@3,0 + 0,2@4,5" $BIN wasserstein
confere "geodésica metade" "W2(mu, mu_0,5) = 0,632456" $BIN wasserstein
confere "EMD" "EMD = 0,200000" $BIN wasserstein

# sinkhorn
confere "sink eps 1" "eps = 1,0: diagonal 0,365529, fora 0,134471, custo 0,268941" $BIN sinkhorn
confere "sink eps 0,5" "eps = 0,5: diagonal 0,440399, fora 0,059601, custo 0,119203" $BIN sinkhorn
confere "sink eps 0,1" "eps = 0,1: diagonal 0,499977, fora 0,000023, custo 0,000045" $BIN sinkhorn
confere "sink 3x3 eps 0,5" "eps = 0,5: custo 0,205802" $BIN sinkhorn
confere "sink 3x3 eps 0,1" "eps = 0,1: custo 0,200000" $BIN sinkhorn

# húngara
confere "húngara A" "Equipe A -> Universidade (2 min)" $BIN hungara
confere "húngara B" "Equipe B -> Mercado (6 min)" $BIN hungara
confere "húngara C" "Equipe C -> Hospital (1 min)" $BIN hungara
confere "húngara D" "Equipe D -> Parque (4 min)" $BIN hungara
confere "húngara total" "Custo mínimo total: 13 minutos" $BIN hungara
confere "húngara Birkhoff" "Birkhoff" $BIN hungara

# baricentro
confere "baricentro valor" "baricentro (pesos 0,5 e 0,5) = 0,5@1 + 0,5@5" $BIN baricentro
confere "baricentro W2 mu1" "W2(mu1, baricentro) = 1,000000" $BIN baricentro
confere "baricentro W2 mu2" "W2(mu2, baricentro) = 1,000000" $BIN baricentro
confere "baricentro deltas" "baricentro = delta_3" $BIN baricentro

# gráfico, logo e página gerados pelo núcleo
confere "grafico título" "Plano ótimo: 75 vagões, custo 635" $BIN grafico
confere "grafico sinkhorn" "eps 0,5 -> custo 0,119203" $BIN grafico
confere "logo título" "ARA 378" $BIN logo
confere "logo slogan" "A terra se move pelo menor custo" $BIN logo
confere "página título" "ARA 378 — Transporte ótimo" $BIN pagina
confere "página custo" "custa <b>635</b>" $BIN pagina
confere "página W2" "1,264911" $BIN pagina

# assets byte a byte iguais ao gerado pelo núcleo
TOTAL=$((TOTAL + 1))
if ! $BIN grafico | cmp -s - assets/grafico.svg; then
  echo "FALHOU: assets/grafico.svg difere do gerado"
  FALHAS=$((FALHAS + 1))
fi
TOTAL=$((TOTAL + 1))
if ! $BIN logo | cmp -s - assets/logo.svg; then
  echo "FALHOU: assets/logo.svg difere do gerado"
  FALHAS=$((FALHAS + 1))
fi

# API JSON
confere "api resumo" '"linguagem":"Visual Basic"' $BIN api resumo
confere "api resumo porta" '"porta":3780' $BIN api resumo
confere "api transporte ótimo" '"custo_otimo":635' $BIN api transporte
confere "api transporte NW" '"custo_canto_noroeste":755' $BIN api transporte
confere "api transporte plano" '"plano":[[0,15,5,0],[15,0,15,0],[0,10,0,15]]' $BIN api transporte
confere "api transporte u" '"u":[0,3,3]' $BIN api transporte
confere "api transporte v" '"v":[6,6,10,2]' $BIN api transporte
confere "api wasserstein" '"w1":1.2,"w2":1.264911,"w2_quadrado":1.6' $BIN api wasserstein classico
confere "api wasserstein delta" '"caso":"delta","w1":3,"w2":3' $BIN api wasserstein delta
confere "api wasserstein divisão" '"monge":false' $BIN api wasserstein divisao
confere "api sinkhorn" '"eps":0.5' $BIN api sinkhorn 0.5
confere "api sinkhorn custo" '"custo":0.119203' $BIN api sinkhorn 0.5
confere "api húngara" '"atribuicao":[2,1,3,4],"custo_minimo":13' $BIN api hungara
confere "api baricentro" '"posicoes":[1,5],"pesos":[0.5,0.5]' $BIN api baricentro

# erros
confere_codigo "api caso inválido" 2 $BIN api wasserstein xyz
confere_codigo "api eps inválido" 2 $BIN api sinkhorn abc
confere_codigo "api eps negativo" 2 $BIN api sinkhorn -1
confere_codigo "api rota desconhecida" 3 $BIN api nada
confere_codigo "comando desconhecido" 2 $BIN explodir
confere "ajuda" "Uso: ./bin/ara378 <comando>" $BIN ajuda

echo "$((TOTAL - FALHAS))/$TOTAL testes passaram"
if [ "$FALHAS" -ne 0 ]; then
  exit 1
fi
