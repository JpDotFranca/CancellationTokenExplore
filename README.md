## Tópicos

### Para que CancellationToken?
- O que faz?
- De que se alimenta?

### O que resolve?

### CancellationToken no Server
- Desfazimento de operações;

### CancellationToken no Client
- Compensação;
- Timeout ao chamar serviço externo;

### Usos Interessantes
- Um CancellationToken para chamadas com Task.WhenAll;
- Loops usando while(!token.IsCancellationRequested);
- Fallback para quando o CancellationToken é acionado;
