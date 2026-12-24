# Event Storming: pagamento com cartão

Continuação do [Domain Storytelling](domain-story-payment.md).

## Linha do tempo

- **Aprovado:** Pedido enviado → Pagamento autorizado → Pagamento capturado
- **Recusado:** Pedido enviado → Pagamento recusado
- **Desistência:** Pagamento autorizado → Autorização cancelada
- **Estorno:** Pagamento capturado → Estorno solicitado → Pagamento estornado

## Comandos e eventos

| Quem pede | Comando | Evento |
|---|---|---|
| Maria | Enviar pedido | Pedido enviado |
| Loja | Autorizar pagamento | Pagamento autorizado ou Pagamento recusado |
| Loja | Capturar pagamento | Pagamento capturado |
| Loja | Cancelar autorização | Autorização cancelada |
| Maria | Solicitar estorno | Estorno solicitado |
| Loja | Estornar pagamento | Pagamento estornado |

O comando é um pedido e pode ser negado. O evento é um fato que já aconteceu.

## Políticas

- Sempre que o pagamento for autorizado, notificar Maria.

## Diagrama

```mermaid
flowchart LR
    C1[Enviar pedido] --> E1([Pedido enviado])
    E1 --> C2[Autorizar pagamento]
    C2 --> E2([Pagamento autorizado])
    C2 --> E3([Pagamento recusado])
    E2 --> C3[Capturar pagamento]
    C3 --> E4([Pagamento capturado])
    E2 --> C4[Cancelar autorização]
    C4 --> E5([Autorização cancelada])
    E4 --> C5[Solicitar estorno]
    C5 --> E6([Estorno solicitado])
    E6 --> C6[Estornar pagamento]
    C6 --> E7([Pagamento estornado])
    E2 -. política .-> C7[Notificar Maria]
```

Retângulos são comandos; formas arredondadas são eventos.

## Contextos delimitados

| Contexto | Responsabilidade | Publica | Escuta |
|---|---|---|---|
| Pagamentos | Pedido de pagamento, autorização, captura, cancelamento e estorno | Os eventos da tabela de comandos | Resultado da análise de risco |
| Contas | Clientes, contas, saldo e lançamentos | Nenhum neste fluxo | Nenhum neste fluxo |
| Antifraude | Avaliar, antes da autorização, se a compra parece feita pela própria cliente | Resultado da análise de risco | Pedido enviado |
| Notificações | Avisar a cliente | Nenhum neste fluxo | Pagamento autorizado |

O pagamento com cartão usa limite de crédito, e não o saldo da conta. Por isso o contexto de Contas não reage a este fluxo.

## Candidatos a agregado

| Candidato | Contexto | Regras que protege | É agregado? |
|---|---|---|---|
| `Payment` (novo) | Pagamentos | Só é possível capturar se autorizado; só é possível estornar se capturado; só é possível cancelar a autorização se autorizado e não capturado | Sim |
| `Account` | Contas | Depósito e saque com valor maior que zero; saque nunca maior que o saldo | Sim |
| `Customer` | Contas | Nome preenchido e e-mail em formato válido; o CPF identifica o cliente | Candidato fraco: valida na criação e não recebe comandos que mudem o estado |
| `Invoice` | Contas | Valor maior que zero; multa e juros depois do vencimento | Candidato fraco: valida na criação e não recebe comandos que mudem o estado |

## Pontos de dúvida

1. A análise de risco bloqueia a autorização ou só informa o Banco emissor?
2. Maria também deve ser avisada da recusa e do estorno?
3. A Loja pode recusar uma solicitação de estorno? Qual evento registra isso?
4. O que acontece se a captura chegar depois de a autorização vencer?
