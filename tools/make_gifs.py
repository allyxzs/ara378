#!/usr/bin/env python3
"""Gera assets/demo.gif e assets/print.png (820x460) a partir da
saída REAL de `./bin/ara378 demo`, desenhada como placa de estação
do mapa de metrô da Vila do Transporte (linhas coloridas, estações
como círculos brancos de borda grossa). Só PIL + fontes DejaVu.
"""
import os
import subprocess

from PIL import Image, ImageDraw, ImageFont

RAIZ = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
LARGURA, ALTURA = 820, 460
PAPEL = (244, 241, 234)
GRADE = (227, 221, 208)
TINTA = (28, 39, 51)
CINZA = (93, 109, 126)
AZUL = (20, 80, 160)
VERMELHO = (192, 57, 43)
VERDE = (30, 132, 73)
AMARELO = (184, 134, 11)
CORES = [AZUL, VERMELHO, VERDE, AMARELO]

FONTE_MONO = "/usr/share/fonts/truetype/dejavu/DejaVuSansMono.ttf"
FONTE_SANS = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"


def estacao(d, cx, cy, cor, raio=9):
    d.ellipse([cx - raio, cy - raio, cx + raio, cy + raio],
              fill=(255, 255, 255), outline=cor, width=4)


def mapa(d):
    """Fundo de mapa: grade discreta + linhas à direita."""
    for x in range(0, LARGURA, 82):
        d.line([(x, 0), (x, ALTURA)], fill=GRADE, width=1)
    for y in range(0, ALTURA, 60):
        d.line([(0, y), (LARGURA, y)], fill=GRADE, width=1)
    # Linha 1 azul (vertical à direita, com dobra)
    d.line([(700, 86), (700, 300), (760, 360), (760, 440)],
           fill=AZUL, width=8, joint="curve")
    # Linha 2 vermelha (diagonal)
    d.line([(620, 440), (760, 300), (760, 120)],
           fill=VERMELHO, width=8, joint="curve")
    # Linha 3 verde (horizontal embaixo)
    d.line([(560, 420), (700, 420)], fill=VERDE, width=8)
    # Linha 4 amarela
    d.line([(640, 86), (640, 200), (700, 260)],
           fill=AMARELO, width=8, joint="curve")
    estacao(d, 700, 86, AZUL)
    estacao(d, 700, 180, AZUL)
    estacao(d, 700, 300, AZUL, raio=11)
    estacao(d, 760, 120, VERMELHO)
    estacao(d, 760, 300, VERMELHO)
    estacao(d, 640, 86, AMARELO)
    estacao(d, 640, 200, AMARELO)
    estacao(d, 620, 420, VERDE)


def placa():
    img = Image.new("RGB", (LARGURA, ALTURA), PAPEL)
    d = ImageDraw.Draw(img)
    mapa(d)
    # placa de estação no topo
    d.rectangle([0, 0, LARGURA, 58], fill=AZUL)
    d.rectangle([0, 58, LARGURA, 66], fill=VERMELHO)
    fonte = ImageFont.truetype(FONTE_SANS, 24)
    d.text((24, 14), "ARA 378 · Vila do Transporte", font=fonte,
           fill=(255, 255, 255))
    fonte2 = ImageFont.truetype(FONTE_MONO, 13)
    d.text((500, 22), "$ ./bin/ara378 demo", font=fonte2,
           fill=(210, 225, 245))
    # selos das linhas no rodapé esquerdo
    fonte3 = ImageFont.truetype(FONTE_SANS, 13)
    for k, cor in enumerate(CORES):
        x = 24 + k * 46
        d.rounded_rectangle([x, ALTURA - 34, x + 38, ALTURA - 10],
                            radius=5, fill=cor)
        d.text((x + 8, ALTURA - 30), "L%d" % (k + 1), font=fonte3,
               fill=(255, 255, 255))
    return img


def desenha_linhas(img, linhas, y0, passo, tamanho):
    d = ImageDraw.Draw(img)
    fonte = ImageFont.truetype(FONTE_MONO, tamanho)
    for i, linha in enumerate(linhas):
        cor = TINTA
        if linha.startswith("["):
            cor = AZUL
        d.text((24, y0 + i * passo), linha, font=fonte, fill=cor)


def main():
    demo = subprocess.run([os.path.join(RAIZ, "bin", "ara378"), "demo"],
                          capture_output=True, text=True,
                          encoding="utf-8", check=True).stdout
    linhas = demo.rstrip("\n").split("\n")

    # print.png: a demo inteira na placa
    img = placa()
    desenha_linhas(img, linhas, y0=76, passo=10, tamanho=10)
    img.save(os.path.join(RAIZ, "assets", "print.png"))

    # demo.gif: as linhas vão aparecendo (janela rolante de 20);
    # ~15 s no total.
    visiveis = 20
    quadros = []
    reveladas = list(range(2, len(linhas) + 1, 2))
    if reveladas[-1] != len(linhas):
        reveladas.append(len(linhas))
    for n in reveladas:
        img = placa()
        janela = linhas[max(0, n - visiveis):n]
        desenha_linhas(img, janela, y0=86, passo=16, tamanho=14)
        quadros.append(img)
    for _ in range(4):
        img = placa()
        desenha_linhas(img, linhas[-visiveis:], y0=86, passo=16,
                       tamanho=14)
        quadros.append(img)
    duracao = round(15000 / len(quadros))
    quadros[0].save(os.path.join(RAIZ, "assets", "demo.gif"),
                    save_all=True, append_images=quadros[1:],
                    duration=duracao, loop=0)
    print("demo.gif: %d quadros de %d ms (%.1f s); print.png ok"
          % (len(quadros), duracao, len(quadros) * duracao / 1000))


if __name__ == "__main__":
    main()
