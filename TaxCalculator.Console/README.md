# Tax Calculator Console Application

## Estrutura do Projeto Refatorado

### ?? Arquitetura

```
TaxCalculator.Console/
??? Program.cs                          # Entry point (top-level statements)
??? Application.cs                      # Main application orchestrator
??? Configuration/
?   ??? ServiceCollectionExtensions.cs  # DI configuration
??? Data/
?   ??? DatabaseSeeder.cs              # Database initialization
??? Models/
?   ??? TaxCalculationResult.cs        # Application DTOs (records)
??? Services/
?   ??? ITaxCalculationService.cs      # Application service interface
?   ??? TaxCalculationService.cs       # Application service (adapter)
??? UI/
    ??? ConsoleOutput.cs               # Console output formatting
```

### ?? Melhores Práticas Aplicadas

#### 1. **Separation of Concerns (SoC)**
- **Configuration**: Extensões de DI isoladas
- **Data**: Seed de dados separado
- **Services**: Camada de aplicação que usa o domínio
- **Models**: DTOs para transferência de dados
- **UI**: Apresentação isolada da lógica
- **Domain**: Lógica de negócio permanece intocada

#### 2. **Layered Architecture**
- **Presentation Layer** (UI): ConsoleOutput
- **Application Layer** (Services): TaxCalculationService
- **Domain Layer** (TaxCalculator.Domain): TaxCalculator, RateProvider, etc.
- **Infrastructure Layer** (Data, Configuration): DatabaseSeeder, DI setup

#### 3. **Dependency Injection**
- Configuração centralizada via métodos de extensão
- Scopes apropriados para cada serviço
- Interfaces para inversão de dependências

#### 4. **Async/Await**
- Métodos assíncronos para operações potencialmente demoradas
- Preparado para escalabilidade futura

#### 5. **Records para DTOs**
- `TaxCalculationResult` como record immutable
- Código mais conciso e seguro
- Separação entre modelo de domínio e modelo de apresentação

#### 6. **Extension Methods**
- `AddTaxCalculatorServices()` para configuração limpa
- Reutilizável e testável

#### 7. **Single Responsibility Principle (SRP)**
- Cada classe tem uma única responsabilidade
- Facilita testes e manutenção

#### 8. **Interface Segregation**
- Interfaces específicas e focadas
- Melhor testabilidade com mocks

#### 9. **Top-Level Statements**
- Program.cs limpo e focado
- Menos boilerplate code

#### 10. **Adapter Pattern**
- `TaxCalculationService` atua como adapter
- Converte entre domínio e DTOs de aplicação
- Não modifica a lógica de domínio

### ?? Como Executar

```bash
dotnet run --project TaxCalculator.Console\TaxCalculator.Console.csproj
```

### ?? Benefícios da Refatoração

1. **Testabilidade**: Todas as classes podem ser testadas isoladamente
2. **Manutenibilidade**: Código organizado e fácil de entender
3. **Escalabilidade**: Fácil adicionar novos recursos
4. **Reusabilidade**: Componentes podem ser reutilizados
5. **Legibilidade**: Código mais limpo e autodocumentado
6. **Separação de Camadas**: Domínio isolado da aplicação

### ?? Componentes

#### `Application.cs`
Orquestra a execução da aplicação, gerenciando o fluxo principal.

#### `ServiceCollectionExtensions.cs`
Centraliza a configuração de Dependency Injection para serviços de domínio.

#### `DatabaseSeeder.cs`
Responsável por inicializar o banco de dados com dados de teste.

#### `TaxCalculationService.cs`
**Camada de aplicação** que:
- Usa `TaxCalculator.Domain.TaxCalculator` para cálculos
- Transforma resultados em DTOs de aplicação
- Não contém lógica de negócio (apenas coordenação)

#### `TaxCalculationResult.cs`
Record imutável que representa o resultado de um cálculo no contexto da aplicação console.

#### `ConsoleOutput.cs`
Gerencia toda a apresentação no console.

### ??? Princípios Arquiteturais

- **Console**: Camada de aplicação e infraestrutura
- **Domain**: Mantém toda a lógica de negócio (intocada)
- **Adapter Pattern**: TaxCalculationService adapta domínio para aplicação
- **DTO Pattern**: TaxCalculationResult para transferência de dados
- **Camadas bem definidas e respeitadas**
- **Fluxo unidirecional**: UI ? Application ? Domain

### ?? Fluxo de Dados

```
User Input
    ?
Application.cs (Orchestrator)
    ?
ITaxCalculationService (Interface)
    ?
TaxCalculationService (Adapter)
    ?
Domain.TaxCalculator (Domain Logic)
    ?
TaxCalculationResult (DTO)
    ?
ConsoleOutput (Presentation)
    ?
User Output
```
