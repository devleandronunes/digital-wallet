# Backlog: pagamento com cartão

Histórias derivadas do [Event Storming](event-storming-payment.md). Os termos estão no [glossário](glossary.md).

## Definition of Ready (pronta para começar)

- Quem, o quê e por quê definidos.
- Critérios de aceite de sucesso e de recusa.
- Termos presentes no glossário.
- Nenhuma dúvida em aberto que mude a regra.

## Definition of Done (pronta de verdade)

- Um teste para cada critério de aceite.
- Todos os testes verdes.
- Commit feito e enviado.

## Autorizar pagamento

**Como** Loja, **quero** autorizar o pagamento, **para** saber que a cliente tem limite antes de separar o produto.

- **Dado** um pagamento de R$ 200,00 e um limite de R$ 300,00, **quando** a Loja pede a autorização, **então** o pagamento é autorizado, R$ 200,00 são reservados e o limite disponível passa a R$ 100,00.
- **Dado** um pagamento de R$ 200,00 e um limite de R$ 100,00, **quando** a Loja pede a autorização, **então** o pagamento é recusado e o limite não muda.

## Capturar pagamento

**Como** Loja, **quero** capturar o pagamento, **para** receber pela venda.

- **Dado** um pagamento de R$ 200,00 autorizado, **quando** a Loja captura, **então** o pagamento passa a capturado e a cobrança de R$ 200,00 entra na fatura.
- **Dado** um pagamento de R$ 200,00 recusado, **quando** a Loja tenta capturar, **então** a captura é negada e nada é cobrado.

## Cancelar autorização

**Como** Loja, **quero** cancelar a autorização, **para** liberar o limite da cliente.

- **Dado** um pagamento de R$ 200,00 autorizado, **quando** a Loja cancela a autorização, **então** a autorização é cancelada e os R$ 200,00 voltam ao limite.
- **Dado** um pagamento de R$ 200,00 capturado, **quando** a Loja tenta cancelar a autorização, **então** o cancelamento é negado e a cobrança continua na fatura.

## Estornar pagamento

**Como** Loja, **quero** estornar o pagamento, **para** devolver o valor à cliente pelo produto devolvido.

- **Dado** um pagamento de R$ 200,00 capturado, **quando** a Loja estorna, **então** o pagamento passa a estornado, a cobrança sai da fatura e os R$ 200,00 voltam ao limite.
- **Dado** um pagamento de R$ 200,00 autorizado, **quando** a Loja tenta estornar, **então** o estorno é negado e a reserva no limite não muda.
