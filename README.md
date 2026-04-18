# Gerenciar Acessos

Ferramenta de administração para servidores Windows Server com Terminal Services / RDP. Desenvolvida em **C# / Windows Forms** com **Microsoft Visual Studio 2022**.

> **Licença livre** — baixe, use e modifique à vontade.

---

## Funcionalidades

### Usuários
Exibe todos os usuários conectados na sessão RDS/RDP com status em tempo real (Online, Ocioso). Permite realizar logoff, controle remoto da sessão (visualizar ou controlar), abrir terminal direto na sessão do usuário e enviar mensagens.

![Usuários](images/aba_usuarios.png)

#### Relatório de Atividade
Histórico das ações registradas pelo sistema (processos iniciados/encerrados, logon/logoff de usuários) dos últimos 30 dias, com filtro de busca e exportação em TXT.

![Relatório](images/aba_usuarios_relatorio.png)

---

### Processos
Lista todos os processos em execução com consumo de CPU e memória. Permite encerrar processos e abrir o diretório do executável.

![Processos](images/aba_processos.png)

---

### Serviços
Gerencia os serviços do Windows: iniciar, parar, alterar o tipo de inicialização (Manual / Automático), desativar e abrir o diretório do serviço.

![Serviços](images/aba_servicos.png)

---

### Agendador
Visualiza e gerencia as tarefas agendadas do Windows. Exibe status e próxima execução. Permite executar, finalizar, ativar/desativar, excluir tarefas e acessar as propriedades.

![Agendador](images/aba_agendador.png)

---

### Impressoras
Lista as impressoras redirecionadas de cada usuário conectado, facilitando o suporte ao identificar qual impressora pertence a qual sessão.

![Impressoras](images/aba_impressoras.png)

---

### Eventos
Exibe os eventos de erro do Windows das últimas 24 horas. Clicando em um evento, os detalhes são abertos em um arquivo de texto.

![Eventos](images/aba_eventos.png)

![Detalhes do Evento](images/aba_eventos_mostraRelatorio.png)

---

### APPs
Atalhos rápidos para ferramentas administrativas comuns do Windows (Gerenciador de Tarefas, FileZilla, TreeSize, IIS, Firewall, GPUpdate, etc.).

![APPs](images/aba_apps.png)

---

### INFO
Informações do hardware e sistema operacional do servidor: SO, núcleos de CPU, memória RAM, hostname, IP e espaço em disco.

![INFO](images/aba_info.png)

---

## Requisitos

- Windows Server 2016 / 2019 / 2022
- .NET Framework 4.8 ou superior
- Executar com permissões de **Administrador**

## Como usar

1. Clone ou baixe o repositório
2. Abra a solução `DerrubaProcessos.sln` no Visual Studio 2022
3. Compile e execute — ou use o executável gerado em `bin/Release`

A aplicação atualiza os dados automaticamente a cada 3 segundos.
