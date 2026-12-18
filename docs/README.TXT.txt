Allison Philomeno github: https://github.com/RickyNonDev/CampusLabInfnetProject
Video inicial monstrando o programa: https://www.loom.com/share/c1b646579dba4a2ba71925b0783e9e4b

Escopo do Projeto Simples (Versão Inicial)
Objetivo: Controlar o inventário de equipamentos tecnológicos do laboratório (como notebooks, projetores, câmeras e microfones) e o ciclo de empréstimos entre solicitantes (alunos e professores) e responsáveis pelo laboratório (funcionários), substituindo controles manuais e planilhas.

Versão 1:

Consulta do inventário e da situação atual de cada unidade (disponível, reservado, emprestado ou em manutenção).

Solicitação de empréstimo com validação básica de elegibilidade (cadastro ativo, sem atraso, limite de até 2 empréstimos/solicitações simultâneas e item disponível).

Análise (autorizar ou rejeitar), cancelamento antes da retirada, confirmação de retirada com prazo de 7 dias corridos e registro de devolução mantendo o histórico.

Cadastro de equipamentos e bloqueio/liberação para manutenção apenas quando o item estiver disponível

Versão 2: 
Definição de papeis de dominio com enum.cs

Superclasse abstrata usuario pra ser usada como molde que solicitante e responsavel pelo laboratorio herdam

Emprestimo e Registros: com emprestimo controlando o ciclo de "vida" incluindo um prazo de 7 dias, metodo para verificar o atraso e uma composição de registro garantindo que ele não seja excluido nem alterado pós devolução

Equipamento: representação de cada unidade física com código de patrimonio unico protegendo as transições de estado

Inventario do laboratorio: usando dicionario para consulta rápidas por matricula e patrimonio, list para armazenar os equipamentos e empréstimos com um array para as categoria padrão