# Domain Storytelling: pagamento com cartão

Cenário: Maria compra um fone de R$ 200,00 em uma loja online e paga com cartão de crédito.

## Atores

- **Cliente (Maria):** quem compra e paga com o cartão de crédito.
- **Loja:** quem vende o fone e pede o pagamento, a captura e o estorno.
- **Gateway de pagamento:** quem leva os pedidos da Loja ao Banco emissor e traz as respostas.
- **Banco emissor:** quem emitiu o cartão, define o limite e decide se o pagamento é aprovado.

## Objetos de trabalho

- **Pedido:** o que Maria quer comprar, com o valor a pagar.
- **Dados do cartão:** o que identifica o cartão usado no pagamento.
- **Valor:** a quantia do pedido, da reserva ou do estorno.
- **Pagamento:** a quantia que Maria quer pagar pela compra.
- **Limite:** o quanto Maria ainda pode gastar no crédito.
- **Autorização:** a resposta do Banco emissor que reserva o valor no limite, ainda sem cobrar.
- **Recusa:** a resposta que nega o pagamento, com o motivo.
- **Captura:** o pedido da Loja para transformar a reserva em cobrança.
- **Cobrança:** o valor que Maria passa a dever.
- **Fatura:** a lista das cobranças que Maria precisa pagar ao Banco emissor.
- **Estorno:** a devolução de um valor já cobrado.
- **Confirmação:** o aviso de que um pedido, captura ou estorno deu certo.

## História 1: pagamento aprovado

1. Maria **envia** o *pedido* do fone para a Loja.
2. A Loja **pede** os *dados do cartão* para Maria.
3. Maria **envia** os *dados do cartão* para a Loja.
4. A Loja **envia** os *dados do cartão* e o *valor do pedido* para o Gateway.
5. O Gateway **envia** os *dados do cartão* e o *valor do pedido* para o Banco emissor.
6. O Banco emissor **aprova** o *pagamento* e **reserva** o *valor* no limite de Maria.
7. O Banco emissor **envia** a *autorização* para o Gateway.
8. O Gateway **envia** a *autorização* para a Loja.
9. A Loja **envia** a *confirmação do pedido* para Maria.
10. A Loja **separa** o *fone* no estoque.
11. A Loja **pede** a *captura* para o Gateway.
12. O Gateway **envia** o *pedido de captura* para o Banco emissor.
13. O Banco emissor **transforma** a *reserva* em *cobrança*.
14. O Banco emissor **envia** a *confirmação da captura* para o Gateway.
15. O Gateway **envia** a *confirmação da captura* para a Loja.
16. O Banco emissor **inclui** a *cobrança* na fatura de Maria.

```mermaid
sequenceDiagram
    autonumber
    actor M as Maria
    participant L as Loja
    participant G as Gateway
    participant B as Banco emissor
    M->>L: pedido do fone
    L->>M: pede os dados do cartão
    M->>L: dados do cartão
    L->>G: dados do cartão e valor do pedido
    G->>B: dados do cartão e valor do pedido
    B->>B: aprova o pagamento e reserva o valor no limite
    B->>G: autorização
    G->>L: autorização
    L->>M: confirmação do pedido
    L->>L: separa o fone no estoque
    L->>G: pede a captura
    G->>B: pedido de captura
    B->>B: transforma a reserva em cobrança
    B->>G: confirmação da captura
    G->>L: confirmação da captura
    B->>B: inclui a cobrança na fatura de Maria
```

## História 2: pagamento recusado

Frases 1 a 5 iguais à história 1.

6. O Banco emissor **recusa** o *pagamento* porque o limite de Maria é menor que o valor do pedido.
7. O Banco emissor **envia** a *recusa* para o Gateway.
8. O Gateway **envia** a *recusa* para a Loja.
9. A Loja **envia** a *recusa do pedido* para Maria.

O limite de Maria não muda, porque nada foi reservado.

```mermaid
sequenceDiagram
    autonumber
    actor M as Maria
    participant L as Loja
    participant G as Gateway
    participant B as Banco emissor
    M->>L: pedido do fone
    L->>M: pede os dados do cartão
    M->>L: dados do cartão
    L->>G: dados do cartão e valor do pedido
    G->>B: dados do cartão e valor do pedido
    B->>B: recusa o pagamento, limite menor que o valor
    B->>G: recusa
    G->>L: recusa
    L->>M: recusa do pedido
```

## História 3: estorno depois da captura

Depois das frases 1 a 16 da história 1.

1. Maria **envia** o *pedido de estorno* do fone para a Loja.
2. A Loja **pede** o *motivo do estorno* para Maria.
3. Maria **envia** o *motivo do estorno* para a Loja: o fone chegou com defeito.
4. A Loja **envia** o *motivo* e o *valor do estorno* para o Gateway.
5. O Gateway **envia** o *motivo* e o *valor do estorno* para o Banco emissor.
6. O Banco emissor **aprova** o *estorno* e **devolve** o *valor* ao limite de Maria.
7. O Banco emissor **remove** a *cobrança* da fatura de Maria.
8. O Banco emissor **envia** a *confirmação do estorno* para o Gateway.
9. O Gateway **envia** a *confirmação do estorno* para a Loja.
10. A Loja **envia** a *confirmação do estorno* para Maria.

```mermaid
sequenceDiagram
    autonumber
    actor M as Maria
    participant L as Loja
    participant G as Gateway
    participant B as Banco emissor
    M->>L: pedido de estorno do fone
    L->>M: pede o motivo do estorno
    M->>L: motivo, o fone chegou com defeito
    L->>G: motivo e valor do estorno
    G->>B: motivo e valor do estorno
    B->>B: aprova o estorno e devolve o valor ao limite
    B->>B: remove a cobrança da fatura de Maria
    B->>G: confirmação do estorno
    G->>L: confirmação do estorno
    L->>M: confirmação do estorno
```

## Autorizar, capturar e estornar

- **Autorizar** reserva o valor no limite. Ainda não há cobrança.
- **Capturar** transforma a reserva em cobrança, que entra na fatura.
- **Estornar** é outra operação porque a cobrança já existe: não basta liberar uma reserva, é preciso devolver o que foi cobrado.

## Dúvidas para o especialista de negócio

1. Quando a contestação (*chargeback*) é usada no lugar da devolução pela Loja?
2. Quanto tempo a autorização vale se a Loja não capturar?
3. A Loja pode capturar um valor menor que o autorizado?
4. O estorno pode ser parcial?
5. Se a fatura já foi paga quando o estorno acontece, como Maria recebe o valor de volta?
6. O Banco emissor avalia o motivo do estorno, ou só a Loja decide?

## Termos no código

| Termo | Situação |
|---|---|
| Valor | Já existe: `Money` |
| Cliente | Já existe: `Customer` |
| Conta | Já existe: `Account` (conta digital, diferente do limite do cartão) |
| Lançamento | Já existe: `Transaction` (hoje só depósito e saque) |
| Boleto | Já existe: `Invoice` (diferente da fatura do cartão) |
| Pedido, pagamento, dados do cartão, limite, autorização, recusa, captura, cobrança, fatura, estorno, confirmação | Novos |
