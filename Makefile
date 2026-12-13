# Makefile do ARA 378 — Transporte ótimo em Visual Basic.
# DOTNET pode apontar para o SDK (ex.: DOTNET=~/dotnet/dotnet).

DOTNET ?= dotnet
export DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_NOLOGO=1
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1

.PHONY: build test demo grafico logo serve clean

build:
	$(DOTNET) build src/ara378.vbproj -c Release -o build --nologo -v q

test: build
	sh tests/testes.sh

demo: build
	./bin/ara378 demo

grafico: build
	./bin/ara378 grafico > assets/grafico.svg

logo: build
	./bin/ara378 logo > assets/logo.svg

serve: build
	./bin/ara378 serve 3780

clean:
	rm -rf build src/bin src/obj
