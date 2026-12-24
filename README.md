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

## Segurança e transparência
Detectar o processo cs2.exe não significa estar conectado ao servidor nem controlar bots. Não serão usados injeção de DLL, manipulação de memória, bypass de VAC ou mecanismos furtivos.

## Build
O workflow em .github/workflows/build-windows.yml compila e publica o launcher para Windows x64 usando .NET 10. O executável só será distribuído depois de uma compilação bem-sucedida.
