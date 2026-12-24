# Linguagem ubíqua

Cada termo tem um só significado e um só nome no código.

| Termo | Nome no código | Contexto | Definição |
|---|---|---|---|
| Cliente | `Customer` | Contas | Quem tem conta e paga, identificada pelo CPF |
| Conta | `Account` | Contas | Onde fica o dinheiro da cliente, diferente do limite do cartão |
| Lançamento | `Transaction` | Contas | Registro de depósito ou saque na conta |
| Boleto | `Invoice` | Contas | Valor com vencimento, com multa e juros após o atraso |
| Valor | `Money` | Todos | Quantia em reais, nunca negativa |
| Loja | `Merchant` | Pagamentos | Quem vende e pede autorização, captura, cancelamento e estorno |
| Gateway de pagamento | `PaymentGateway` | Pagamentos | Leva os pedidos da Loja ao Banco emissor e traz as respostas |
| Banco emissor | `Issuer` | Pagamentos | Emitiu o cartão, define o limite e decide a autorização |
| Pedido | `Order` | Pagamentos | O que a cliente quer comprar, com o valor |
| Pagamento | `Payment` | Pagamentos | A cobrança de um pedido e o estado em que ela está |
| Cartão | `Card` | Pagamentos | Meio de pagamento que usa o limite de crédito |
| Limite | `CreditLimit` | Pagamentos | Quanto a cliente ainda pode gastar no crédito |
| Autorizar | `Authorize` | Pagamentos | Reservar o valor no limite, sem cobrar |
| Recusar | `Decline` | Pagamentos | Negar a autorização |
| Capturar | `Capture` | Pagamentos | Transformar a reserva em cobrança |
| Cancelar autorização | `Void` | Pagamentos | Liberar a reserva antes da captura |
| Solicitar estorno | `RequestRefund` | Pagamentos | A cliente pede a devolução à Loja |
| Estornar | `Refund` | Pagamentos | Devolver um valor já capturado |
| Cobrança | `Charge` | Pagamentos | Valor que a cliente passa a dever |
| Fatura | `CardStatement` | Pagamentos | Cobranças do cartão a pagar ao Banco emissor, diferente do boleto |
| Análise de risco | `RiskAssessment` | Antifraude | Avaliação de a compra ter sido feita pela própria cliente |
| Notificação | `Notification` | Notificações | Aviso enviado à cliente |
