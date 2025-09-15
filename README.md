# Dungeon Manager

Sistema de auxílio para mesas de RPG adaptado para .NET Core com frontend Angular.

## Funcionalidades

- **Gerenciamento de Personagens**: Criação, edição e gerenciamento de personagens (PJs e PDMs)
- **Sistema de Combate**: Controle de iniciativa, turnos e rodadas
- **Gerenciamento de Efeitos**: Aplicação de condições e efeitos aos personagens
- **Interface Web Moderna**: Frontend responsivo em Angular

## Tecnologias

### Backend (.NET Core)
- .NET 8.0
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server LocalDB
- Arquitetura em camadas (Core, Infrastructure, API)

### Frontend (Angular)
- Angular 17
- TypeScript
- SCSS
- RxJS

## Estrutura do Projeto

```
DungeonManager/
├── src/
│   ├── DungeonManager.API/          # API Web
│   ├── DungeonManager.Core/         # Entidades e interfaces
│   └── DungeonManager.Infrastructure/ # Implementações e dados
├── client/                          # Frontend Angular
└── DungeonManager.sln              # Solução .NET
```

## Como Executar

### Pré-requisitos
- .NET 8.0 SDK
- Node.js 18+
- SQL Server LocalDB

### Backend
1. Navegue para a pasta `src/DungeonManager.API`
2. Execute: `dotnet restore`
3. Execute: `dotnet run`
4. A API estará disponível em `https://localhost:7001`

### Frontend
1. Navegue para a pasta `client`
2. Execute: `npm install`
3. Execute: `npm start`
4. A aplicação estará disponível em `http://localhost:4200`

## API Endpoints

### Personagens
- `GET /api/personagens` - Listar todos os personagens
- `GET /api/personagens/pjs` - Listar apenas PJs
- `GET /api/personagens/pdms` - Listar apenas PDMs
- `GET /api/personagens/ativos` - Listar personagens ativos
- `GET /api/personagens/{id}` - Obter personagem por ID
- `POST /api/personagens` - Criar novo personagem
- `PUT /api/personagens/{id}` - Atualizar personagem
- `DELETE /api/personagens/{id}` - Excluir personagem
- `PATCH /api/personagens/{id}/toggle-status` - Alternar status
- `POST /api/personagens/{id}/clone` - Clonar personagem
- `PATCH /api/personagens/{id}/hp` - Atualizar HP
- `PATCH /api/personagens/{id}/ca` - Atualizar CA

## Funcionalidades Principais

### Gerenciamento de Personagens
- Criação de personagens com atributos básicos
- Diferenciação entre PJs e PDMs
- Sistema de status (ativo/inativo)
- Clonagem de personagens para combate
- Aplicação de condições e efeitos

### Sistema de Combate
- Seleção de personagens para combate
- Definição de iniciativa
- Controle de turnos e rodadas
- Reordenação de personagens na iniciativa
- Atualização de HP e CA durante o combate

### Efeitos e Condições
- Aplicação de efeitos positivos e negativos
- Efeitos contínuos e instantâneos
- Controle de duração
- Afetação de atributos (CA, HP)

## Desenvolvimento

### Adicionando Novas Funcionalidades
1. Crie as entidades no projeto `DungeonManager.Core`
2. Implemente os repositórios no projeto `DungeonManager.Infrastructure`
3. Crie os serviços de negócio
4. Implemente os controllers na API
5. Crie os componentes Angular no frontend

### Banco de Dados
O projeto usa Entity Framework Core com Code First. Para aplicar migrações:
```bash
dotnet ef migrations add NomeDaMigracao
dotnet ef database update
```

## Contribuição

1. Fork o projeto
2. Crie uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

## Licença

Este projeto está licenciado sob a Licença Apache 2.0 - veja o arquivo [LICENSE](LICENSE) para detalhes.

## Desenvolvedores

- **Marcos "Coppola" Gonçalves** - *2018* - [Coppolaop](https://github.com/coppolaop)
- **Vitor Abel** - *2018-2019* - [vitor-abel](https://github.com/vitor-abel)
- **Igor Huayck** - *2019* - [Flaigor](https://github.com/Flaigor)