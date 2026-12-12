# Auditoria técnica de novos assets visuais — 2026-12-12

## Escopo e procedência

- Repositório: `axisogai/GT1-Tone-Studio`.
- Origem efetiva: branch `main`, diretório raiz do repositório.
- Commits de upload: `29b87544a73d1c4f9174d5e10465f6e00f0a56fa`, `1bf4f29069edacd4235ce5206533c71b1225be20` e `37f95d4f8e8ee3f18e5b00595f17ebfbe6cdd54a`.
- A comparação de histórico confirma que os três commits pertencem à linha de histórico de `main`; não pertencem à branch `feature/pedal-color-coding`.
- A branch da PR #1 permanece separada, aberta e em Draft. Nenhum merge ou alteração em `main` foi feito durante esta auditoria.

## Resultado técnico

Foram lidos diretamente do GitHub os 42 arquivos atuais, sem alterar os bytes originais:

| Grupo | Arquivos | Bytes | Resultado estrutural |
|---|---:|---:|---|
| Pedais genéricos BOSS-style | 26 | 16.995.817 | 26/26 PNG válidos |
| Equipamentos reais | 16 | 23.392.780 | 16/16 PNG válidos |
| **Total** | **42** | **40.388.597** | **42/42 PNG válidos** |

Em todos os 42 arquivos:
- Assinatura PNG válida.
- IHDR válido; 8 bits por canal e color type 6 (RGBA).
- CRC de todos os chunks verificado sem erro.
- Chunk IEND presente, sem bytes extras depois do fim do PNG.
- Nenhum SHA de blob Git repetido entre os 42 arquivos examinados.

A auditoria acima comprova a integridade estrutural dos PNGs. Ela **não** substitui a inspeção dos pixels: proporção de alpha transparente/parcial, recorte visual, margens, halos, fundo residual e legibilidade em escala de interface ainda precisam de análise de imagem decodificada.

## Inventário — pedais genéricos

Todos os itens abaixo são ilustrações genéricas. O nome e a cor não identificam modelo BOSS real, algoritmo GT-1 ou função sonora. O sufixo `_nobg` é apenas um rótulo de variante e ainda não comprova transparência efetiva.

| Arquivo | Dimensões | Bytes | Git blob SHA-1 |
|---|---:|---:|---|
| boss black 0.png | 864×1152 | 490.221 | e9cafdd079c9a8973779f80316d5760ff89859c5 |
| boss black 2_nobg.png | 864×1152 | 659.124 | 855a0f9bb79d44ca1985c1d95585a74714013b20 |
| boss black 3.png | 896×1200 | 874.175 | 5a2d07aa5997e086514680393d4430d2756f036a |
| boss black 4_nobg.png | 864×1152 | 582.022 | 96f0e9327d164d7c506d663855d9bc5acb440dfa |
| boss black 5.png | 864×1152 | 500.823 | 0ef07dbb31ca2b9a4bf5b31fd4b923798c8e38cd |
| boss black 6.png | 864×1152 | 551.001 | 9340456e8dffa149e1aeef6111e76ea18768532e |
| boss blue 0.png | 864×1152 | 550.598 | a70f2eab44c4f31de788add8f8afb9297a78217b |
| boss blue 2_nobg.png | 864×1152 | 784.017 | 631420e731a77f753ce83b4fd27eea67f26ee990 |
| boss blue 3.png | 896×1200 | 868.477 | 96059880f1d5f1511d426372e4b740890c2ca695 |
| boss blue 4_nobg.png | 864×1152 | 638.421 | e874048e56a5310a818f41edc151660fd4482ec7 |
| boss blue 5.png | 864×1152 | 661.852 | be555fc45d6e3b5d9c4e3602086401b08d530fe4 |
| boss blue 6_nobg.png | 864×1152 | 815.548 | 2bfef12958894cbbbff7085f7e191e4ecb4a7d1e |
| boss green 0.png | 864×1152 | 353.313 | f30a8d8a45ea927ba2d40de1b7ea3deefce2aa92 |
| boss green 2_nobg.png | 864×1152 | 692.346 | c4a95f3427e693824517fe983554cd3bdc066b53 |
| boss green 3.png | 896×1200 | 890.523 | d3636dc43f21bcb915051c7d888b2effb8bd866d |
| boss green 4_nobg.png | 864×1152 | 805.511 | ca8978d58c46ab2217d03ff3aaff2284f17acad3 |
| boss grey 5.png | 864×1152 | 657.831 | 3603ea0c8c8acbd9964a128d356a46661e817cb5 |
| boss grey 6.png | 864×1152 | 647.525 | ef18bc402b0011edf8a779a4ef3abdee58daee8f |
| boss hot pink 3.png | 864×1152 | 551.341 | e3f94b1c9585b23821f0cca579f192c267ac6402 |
| boss orange 3.png | 864×1152 | 761.536 | 6be7b4335403eff61b83f1e6b8e317b5233b6e62 |
| boss white 0.png | 864×1152 | 609.830 | 61f9a6280db8662e0f1d44e04e13c806742c9d5f |
| boss white 5.png | 864×1152 | 654.000 | 641b08e7c3effc1c865558545ff1652a6f2e46db |
| boss white 6.png | 864×1152 | 561.141 | 3b9c93f17f7e4de4186271c45965129304ce4215 |
| boss yellow 0.png | 864×1152 | 602.111 | 81a18fadb0494ed41c348c1dcd21756272c4561f |
| boss yellow 5.png | 864×1152 | 643.656 | 5aff2d8e77f64a64d7a3c48143e0213d679bae65 |
| boss yellow 6.png | 864×1152 | 588.874 | 5e7a35ef2027d3427b012c7e11cc51ae880adaa0 |

## Inventário — equipamentos reais

A classificação abaixo é preliminar, baseada no nome fornecido e na identidade aparente do equipamento. Não representa aprovação visual nem associação automática com efeitos do GT-1.

| Arquivo | Dimensões | Bytes | Git blob SHA-1 |
|---|---:|---:|---|
| BOSS BD-2 vetorial.png | 1103×1963 | 1.202.744 | d9e92c459b2517bdcacb98b97bed357e3f40ecb9 |
| BOSS CS-3 vetorial.png | 849×1500 | 1.042.104 | 2e6fa704ebf96ba3209b834033dbfb4b81c4b516 |
| BOSS MT-2 vetorial.png | 1092×2070 | 2.685.726 | eafba11d34ce187f9703d1cb666d81523eea049b |
| BOSS OD-1 vetorial.png | 1019×1826 | 1.049.646 | c92540352e74d5aed626ad727e915ccb5d290105 |
| Bogner Uberschall · alto ganho vetorial.png | 1905×810 | 462.941 | 415c2af6e4e08540c1343277049e1263c6877947 |
| Dan Armstrong Orange Squeezer vetorial.png | 994×986 | 721.824 | 853f23775dc44415d4cefe2afc4588a57eae5fef |
| EHX Big Muff vetorial.png | 1327×1629 | 2.524.337 | 7a9f60a8ed65c17727b02551dd7f12cd1135be68 |
| Fender Bassman 4x10 vetorial.png | 1371×1466 | 2.616.969 | d57193cdcc43530bfb320b57fea7412dd076d9ce |
| Ibanez TS-808 vetorial.png | 1147×1836 | 1.183.444 | f4cb392a0927beff152f986932e4b46c0779cbe5 |
| MESA Boogie combo · lead vetorial.png | 1273×1157 | 442.983 | dfbe90daa9ac8882669d1a6c58b550fcf0151178 |
| MESA Dual Rectifier · Modern vetorial.png | 1568×1262 | 2.157.319 | 3ba7383306fa5c01247ad6325b31272a4e61ce54 |
| MESA Dual Rectifier · Vintage vetorial.png | 1430×1447 | 3.138.588 | f54ddafc9c5ef5ceaad64214036347ac5366a077 |
| MXR Dyna Comp vetorial.png | 914×1668 | 706.515 | 09320fe6f3720d815418c76df491c7e4759391d5 |
| Marshall GUVNOR vetorial.png | 1052×1820 | 1.250.938 | 6d8c72baf45327e272769fbc71fccc767156004f |
| Matchless D-C-30 VETORIAL.png | 1462×1116 | 1.950.926 | 69c758042cb41edb38e3b04e139fe04c89da31fa |
| dbx 160X vetorial.png | 2016×336 | 255.776 | e35857f68fa03b60a5f3b4b2ed62edb9f07d09e0 |

## Separação de categorias proposta

- **Pedais de efeito:** BOSS BD-2, CS-3, MT-2, OD-1; Dan Armstrong Orange Squeezer; EHX Big Muff; Ibanez TS-808; MXR Dyna Comp; Marshall Guv'nor.
- **Amplificadores/cabeçotes:** Bogner Uberschall; Fender Bassman 4x10; MESA Boogie combo; MESA Dual Rectifier Modern e Vintage; Matchless D-C-30.
- **Rack:** dbx 160X.
- A classificação dos MESA e do Matchless como amplificadores deve ser mantida distinta da categoria de pedais; o dbx 160X não deve aparecer como pedal de chão.

## Limitações e decisões de segurança

1. Nenhum dos 42 arquivos foi instalado no pacote WPF ou promovido para o manifesto de produção.
2. Nenhuma associação imagem→efeito GT-1 foi criada.
3. Os arquivos `_nobg` não foram aprovados apenas pelo nome; o alpha efetivo precisa ser medido.
4. Os 16 equipamentos reais exigem revisão visual e aprovação individual antes de uso em Studio View.
5. A origem/licença e a integridade binária foram registradas separadamente; a auditoria estrutural não concede direitos de uso nem comprova procedência além do repositório.
6. A PR #1 não deve absorver automaticamente os commits de upload da `main`; qualquer integração deve ocorrer por cópia controlada dos arquivos aprovados para uma branch de trabalho baseada no head atual da PR, preservando a história da `main`.

## Próximas etapas

1. Fazer inspeção pixel-level e visual, com medição de alpha e limites visíveis.
2. Rever a composição dos pedais genéricos e as variantes de controles; manter a quantidade de knobs como atributo ilustrativo, nunca como número de parâmetros GT-1.
3. Revisar separadamente pedais, amplificadores e rack.
4. Comparar o inventário com os assets antigos já existentes em `dev-assets/inbox/`, evitando cópias e colisões de nomes.
5. Só então preparar cópias de integração e atualizar os manifestos; manter a `main` intocada e a PR em Draft.
