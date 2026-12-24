# CS2 AI ARENA — Bot Controller + Smarter Bot

## Pacotes fixados

- Metamod:Source 2.0.0 build 1494 (Windows).
- CounterStrikeSharp 1.0.381 com runtime (Windows).
- Bot Controller v0.10.3 (Metamod + API CounterStrikeSharp).
- CS2 Smarter Bot v1.10.6 (BotState).
- Microsoft Visual C++ Redistributable x64 é requisito do ambiente Windows. Nesta versão o launcher detecta sua presença, mas não instala nem remove o runtime; instale-o pelo distribuidor oficial da Microsoft se estiver ausente.

## O que o launcher faz

1. Baixa os cinco arquivos ZIP das URLs de release fixadas no código.
2. Valida SHA-256 antes de extrair qualquer arquivo.
3. Rejeita entradas ZIP com segmentos de caminho `..` e restringe os destinos a `game/csgo`.
4. Faz backup dos arquivos substituídos em `%LocalAppData%\CS2AIArena\Integrations\backups`.
5. Adiciona `Game csgo/addons/metamod` em `gameinfo.gi`, preservando cópia anterior.
6. Grava um manifesto local para permitir restauração dos arquivos gerenciados.
7. Impede a instalação/restauração quando o processo `cs2` está em execução.

O launcher não distribui os binários upstream dentro do repositório. Os downloads são feitos diretamente das releases oficiais. O rollback restaura os arquivos anteriores e remove os arquivos novos gerenciados. O Visual C++ Redistributable, por ser um runtime compartilhado do Windows, não é removido pelo rollback.

## Antes de instalar

- Selecione a raiz da instalação do servidor CS2 compatível, contendo `game/csgo/gameinfo.gi` e os binários esperados do CS2. Uma instalação comum do cliente Steam não deve ser presumida como servidor pronto.
- Feche o CS2/servidor.
- Confirme que o Visual C++ Redistributable x64 está instalado.
- Use somente em servidor privado/offline sob seu controle.

## Verificação após instalar

A presença dos arquivos no disco não comprova que os plugins foram carregados. Reinicie o servidor e verifique os logs. Use `meta list` para confirmar Metamod/CounterStrikeSharp e `bc_status` para validar o Bot Controller, conforme a documentação upstream. Registre os logs e resultados antes de considerar o teste funcional aprovado.

## Limitações conhecidas desta versão

- A compilação Windows valida o launcher, não o carregamento real dos plugins dentro do CS2.
- A detecção do Visual C++ é implementada; instalação automática do runtime ainda não está implementada.
- A estrutura interna dos arquivos ZIP precisa ser validada contra os releases atuais em um teste de instalação real antes de declarar a integração pronta para uso.
- A instalação foi preparada para Windows; não cobre Linux/dedicated server Linux.
- Não altera opções de inicialização da Steam, configurações de anti-cheat ou matchmaking.

## Licenças

Consulte os avisos e licenças dos projetos upstream antes de redistribuir ou modificar seus componentes:
- https://github.com/XBribo/CS2-Bot-Controller
- https://github.com/ed0ard/CS2-Smarter-Bot
- https://github.com/roflmuffin/CounterStrikeSharp
- https://github.com/alliedmodders/metamod-source
