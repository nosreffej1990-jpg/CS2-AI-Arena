# CS2 AI ARENA

Launcher Windows para um experimento de agentes locais de IA no Counter-Strike 2.

## Estado
Fundação do launcher em desenvolvimento. Ainda não é um bot autônomo de CS2.

## Arquitetura planejada
- Três agentes locais com personalidades, objetivos e contextos separados.
- Melhorias de comportamento dos bots por componentes open-source; não depende de APIs pagas nem de um modelo LLM em tempo real.
- Camada de configuração e diagnóstico do CS2; decisões e automações adicionais serão implementadas somente após validar os pontos de extensão disponíveis.
- Integração com CS2 por interfaces documentadas e autorizadas.
- Telemetria e estatísticas reais, sem simular partidas.

## Integração de melhorias de bots
A primeira base escolhida para avaliação é o [CS2 Bot Improver](https://github.com/ed0ard/CS2-Bot-Improver), mantendo os componentes upstream isolados e versionados. O plano detalhado, dependências, licenças e testes estão em [docs/THIRD_PARTY_INTEGRATION.md](docs/THIRD_PARTY_INTEGRATION.md).

## Segurança e transparência
Detectar o processo cs2.exe não significa estar conectado ao servidor nem controlar bots. Não serão usados injeção de DLL, manipulação de memória, bypass de VAC ou mecanismos furtivos.

O projeto é destinado a partidas offline e servidores privados. Não usar em matchmaking oficial, FACEIT ou servidores públicos de terceiros.

## Launcher e arte
Versão atual do launcher: **0.2.1**. Em Configurações, selecione a pasta do CS2 e o caminho do `Panel.exe` oficial do Bot Improver. O botão **Iniciar Arena** abre esse painel; selecione **Bot Mode** e use **Launch CS2** nele. O launcher não altera automaticamente `gameinfo.gi` nem as opções de inicialização.

A interface WPF usa a arte de Mirage com os três operadores ilustrativos. O arquivo `launcher-hero.webp` deve ser colocado em `src/CS2AIArena.Launcher/Assets/`; ele está no pacote de arte fornecido separadamente. Sem esse arquivo, a interface abre sem a imagem de fundo. O launcher inclui seleção da pasta do CS2, detecção básica de Steam/CS2, diagnóstico e abertura do jogo pela Steam. Ainda não instala nem ativa automaticamente o Bot Improver.

## Build
O workflow em .github/workflows/build-windows.yml compila e publica o launcher para Windows x64 usando .NET 10. O executável só será distribuído depois de uma compilação bem-sucedida.
