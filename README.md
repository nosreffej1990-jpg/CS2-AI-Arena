# CS2 AI ARENA

Launcher Windows para um experimento de agentes locais de IA no Counter-Strike 2.

## Estado
Fundação do launcher em desenvolvimento. Ainda não é um bot autônomo de CS2.

## Arquitetura planejada
- Três agentes locais com personalidades, objetivos e contextos separados.
- Ollama como runtime local, sem depender de APIs pagas.
- Decision Engine determinístico para converter decisões estratégicas em intenções de jogo.
- Integração com CS2 por interfaces documentadas e autorizadas.
- Telemetria e estatísticas reais, sem simular partidas.

## Integração de melhorias de bots
A primeira base escolhida para avaliação é o [CS2 Bot Improver](https://github.com/ed0ard/CS2-Bot-Improver), mantendo os componentes upstream isolados e versionados. O plano detalhado, dependências, licenças e testes estão em [docs/THIRD_PARTY_INTEGRATION.md](docs/THIRD_PARTY_INTEGRATION.md).

## Segurança e transparência
Detectar o processo cs2.exe não significa estar conectado ao servidor nem controlar bots. Não serão usados injeção de DLL, manipulação de memória, bypass de VAC ou mecanismos furtivos.

O projeto é destinado a partidas offline e servidores privados. Não usar em matchmaking oficial, FACEIT ou servidores públicos de terceiros.

## Build
O workflow em .github/workflows/build-windows.yml compila e publica o launcher para Windows x64 usando .NET 10. O executável só será distribuído depois de uma compilação bem-sucedida.
