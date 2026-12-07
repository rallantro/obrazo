# Obrazo
![.NET 10](https://img.shields.io/badge/.NET%2010-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-000000?style=for-the-badge&logo=JSON%20web%20tokens&logoColor=white)
![React](https://img.shields.io/badge/React-20232A?style=for-the-badge&logo=react&logoColor=61DAFB)
![XUnit](https://img.shields.io/badge/xUnit-5C2D91?style=for-the-badge&logo=dotnet&logoColor=white)
![Mantido](https://img.shields.io/badge/Mantido-Sim-brightgreen?style=for-the-badge)
![Licença](https://img.shields.io/badge/License-MIT-yellow?style=for-the-badge)

O **Obrazo** é uma plataforma web desenvolvida para organizar coleções pessoais de obras de entretenimento, permitindo registrar avaliações, opiniões, status e datas de consumo. Seu objetivo é preservar as experiências e memórias dos usuários relacionadas a filmes, séries e outras mídias. A API do projeto foi desenvolvida em C# com .NET 10, enquanto o front-end foi desenvolvido com React.

![Demonstração Obrazo](docs/imgs/demo.gif)
*Tour rápido pela interface do Obrazo*

---
## Sobre o Projeto

O projeto nasceu de um pensamento cotidiano, a sensação de já ter visto algo, mas não se lembrar exatamente qual obra é, nem como ela era. Para resolver isso, me propus a criar uma plataforma, na qual eu seria capaz de armazenar meus comentários, minhas avaliações, o status de uma obra e quando a consumir.

---
### Funcionalidades

O Obrazo oferece recursos para organizar e acompanhar o consumo de obras de entretenimento:

**Gerenciamento de obras**
- Cadastro e Consulta de obras.
- Busca e filtragem por nome e categoria.
- Catálogo de obras compartilhado entre os usuários.

**Coleções pessoais**
- Cadastro, consulta, atualização e exclusão de itens da coleção pessoal.
- Associação de obras à coleção individual de cada usuário.
- Registro de avaliações e opiniões pessoais.
- Acompanhamento do status de consumo.
- Registro da data em que uma obra foi assistida.

**Usuários e segurança**
- Cadastro e autenticação de usuários.
- Autenticação baseada em JWT.
- Proteção de senhas utilizando hash BCrypt.
- Controle de acesso aos dados pessoais de cada usuário.
- Atualização da senha.
- Validação de unicidade de nomes de usuário, sem distinção entre maiúsculas e minúsculas.

![Demonstração Dashboard](docs/imgs/dashboard.gif)
*Dashboard do usuário*

---
### Stack Técnica:
- Backend: **C# / .NET 10 / ASP.NET Core / Entity Framework Core / SQLite**
- Frontend: **React**
- Segurança: **JWT e BCrypt**
- Testes Unitários: **xUnit**

---
## Arquitetura

O Obrazo utiliza uma arquitetura parcialmente organizada em camadas, buscando separar as responsabilidades entre a interface, o processamento das requisições, as regras de negócio e a persistência dos dados.

O backend foi desenvolvido com ASP.NET Core e utiliza Entity Framework Core para comunicação com o banco de dados SQLite. Os controllers atuam como camada de entrada da API: recebem as requisições HTTP, validam os DTOs e delegam as regras de negócio aos serviços especializados. Atualmente, o MediaController utiliza IMediaService, o UserController utiliza IUserService e o MediaUserController utiliza IUserMediaService. O AuthController coordena a autenticação: consulta o AppDbContext para localizar o usuário, usa o PasswordService para verificar a senha e o ITokenService (implementado pelo TokenService) para gerar o JWT. O TokenService recebe a chave de assinatura por meio do IConfiguration, que lê o valor de `Jwt:Key` (User Secrets em desenvolvimento, variável de ambiente em produção).

Os serviços, por sua vez, acessam o AppDbContext para persistência e podem colaborar entre si por meio de injeção de dependência quando um fluxo exige mais de uma responsabilidade. É o caso do login: o AuthController solicita ao PasswordService a verificação da senha e, se as credenciais forem válidas, ao TokenService a geração do token JWT. Essa separação mantém os controllers finos e concentra as regras de negócio na camada de serviços.

```mermaid
flowchart TD
    React[React App]

    subgraph Back [Backend - ASP.NET Core]
        Middleware[JWT Authentication Middleware]

        subgraph Controllers [Controllers]
            Media[MediaController]
            User[UserController]
            MediaUser[MediaUserController]
            Auth[AuthController]
        end

        subgraph Services [Serviços]
            Interface[IUserMediaService]
            UserMedia[UserMediaService]
            InterfaceUser[IUserService]
            UserService[UserService]
            InterfaceMedia[IMediaService]
            Medias[MediaService]
            InterfaceToken[ITokenService]
            Token[TokenService]
            Password[PasswordService]
        end

        Context[AppDbContext]
        EF[Entity Framework Core]
    end

    DB[(SQLite)]

    React <-->|HTTP / JSON| Middleware

    Middleware --> Media
    Middleware --> User
    Middleware --> MediaUser
    Middleware --> Auth

    MediaUser --> Interface
    Interface -.->|Implementada por| UserMedia
    UserMedia --> Context
    User --> InterfaceUser
    InterfaceUser -.-> |Implementada por| UserService
    UserService --> Context
    Media --> InterfaceMedia
    InterfaceMedia -.->|Implementada por| Medias
    Medias --> Context

    
    Auth --> Context

    Auth --> InterfaceToken
    InterfaceToken -.->|Implementada por| Token
    Auth --> Password

    Context --> EF
    EF <-->|Queries / Dados| DB
```

**Fluxo da aplicação:**

1. O usuário interage com a interface desenvolvida em React.
2. O frontend envia requisições HTTP para a API desenvolvida com ASP.NET Core.
3. O middleware de autenticação valida os tokens JWT nas requisições que exigem autorização.
4. Os Controllers processam as requisições, utilizando Services, os quais acessam o `AppDbContext`.
5. O Entity Framework Core realiza as operações de consulta e persistência no banco de dados SQLite.

A autenticação utiliza JWT, enquanto o BCrypt é empregado no processamento e na verificação de senhas.

---
## Como Executar

### Pré-requisitos

Antes de começar, você vai precisar ter instalado em sua máquina as seguintes ferramentas:

*   **[Git](https://git-scm.com/)** (para clonar o repositório)
*   **[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)** (para rodar a API e o Entity Framework)
*   **[Node.js](https://nodejs.org/)** (versão 20.19+ ou 22.12+) e **NPM** (para rodar o frontend React)
*   Um editor de código de sua preferência, como **[Visual Studio](https://visualstudio.microsoft.com/)**, **[VS Code](https://code.visualstudio.com/)** ou **[Rider](https://www.jetbrains.com/rider/)**.

> **Sobre as dependências:**
> *   **React** e **Entity Framework Core** não precisam ser instalados manualmente na sua máquina; eles serão baixados automaticamente para dentro do projeto quando você rodar os comandos `npm install` (frontend) e `dotnet restore` (backend).
> *   Se você precisar rodar comandos de migração do banco de dados, instale a ferramenta do EF Core com: `dotnet tool install --global dotnet-ef`

> **Nota sobre o Banco de Dados:** O projeto utiliza o **SQLite**. Não é necessário instalar nenhum servidor de banco de dados, pois o EF Core gerencia o arquivo localmente. *(Opcional: Caso queira visualizar os dados, você pode usar o [DB Browser for SQLite](https://sqlitebrowser.org/)).*

---

### Como rodar o projeto (Passo a Passo)

**1. Clone o repositório:**
```bash
git clone https://github.com/rallantro/obrazo.git
cd obrazo
```

**2. Configurando a chave do JWT:**

A chave de assinatura não fica no repositório. Configure-a com User Secrets (dentro da pasta do projeto da API):

```bash
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "sua-chave-aleatoria-com-no-minimo-32-caracteres"
```

> Para gerar uma chave aleatória: `openssl rand -base64 48`

**3. Rodando o Backend (API .NET):**
```bash

# Restaure as dependências e aplique as migrations do banco
dotnet restore
dotnet ef database update

# Inicie o servidor
dotnet run
```
*A API estará rodando em `http://localhost:5062` (ou a porta que estiver no seu `launchSettings.json`).*

**4. Rodando o Frontend (React):**
Abra um **novo terminal** e execute:
```bash
# Navegue até a pasta do frontend
cd obrazo-frontend

# Instale as dependências
npm install

# Inicie a aplicação
npm run dev
```
*O frontend estará acessível em `http://localhost:5173` (ou a porta indicada no terminal).*

---
## Detalhes de Implementação

<details>
  <summary><b>Sistema de Autenticação e Segurança</b></summary>
  <p>A segurança da API foi construída utilizando o modelo <i>Stateless</i> com JSON Web Tokens (JWT) e hash de senhas com BCrypt.</p>
  
  <b>1. Cadastro e Proteção de Senhas (BCrypt):</b><br>

  Durante o cadastro, a senha é enviada à API por meio da requisição HTTP, utilizando HTTPS quando a aplicação está configurada para comunicação segura. Antes de armazená-la, a API utiliza BCrypt para gerar um hash da senha. O BCrypt foi escolhido por aplicar um "salt" automático e ser lento por design, o que dificulta ataques de força bruta.
  
  <b>2. Validação de Dados (Data Annotations):</b><br>

  A entrada de dados é validada utilizando <i>Data Annotations</i> nos DTOs (ex: a senha precisa ter no mínimo 6 caracteres e conter pelo menos 1 número).
  
  <b>3. Login e Geração do Token (JWT):</b><br>

No login, a API busca o usuário e usa o método <code>BCrypt.Verify()</code> para comparar a senha digitada com o hash salvo. Se as credenciais forem válidas, o <code>ITokenService</code> gera um JWT assinado com HMAC SHA-256, contendo o ID do usuário e expiração de 1 hora.

<b>4. Gerenciamento da Chave de Assinatura:</b><br>

A chave secreta do JWT não fica no código-fonte. Ela é lida da configuração (<code>Jwt:Key</code>): em desenvolvimento, via <i>User Secrets</i> do .NET; em produção, via variável de ambiente (<code>Jwt__Key</code>). A aplicação não inicia se a chave não estiver configurada. O mesmo valor é usado para assinar os tokens (<code>TokenService</code>) e validá-los (middleware de autenticação).

  ```mermaid
  sequenceDiagram
    autonumber
    actor User as Usuário (React)
    participant DTO as DTO (LoginRequest)
    participant Auth as AuthController
    participant DB as SQLite
    participant Pass as PasswordService
    participant Token as TokenService

    User->>DTO: Envia JSON (Name, Password)
    
    Note over DTO: Barreira de Segurança<br>A API recebe um DTO específico para a operação, evitando expor diretamente a estrutura da entidade User.
    
    DTO->>Auth: Dados prontos
    Auth->>DB: Busca usuário (FirstOrDefault)
    DB-->>Auth: Retorna User (com PasswordHash)
    
    Auth->>Pass: VerifyPassword(senhaDigitada, hashDoBanco)
    
    Note over Pass: BCrypt.Verify()<br>Compara a senha com o hash armazenado
    
    Pass-->>Auth: Retorna true/false
    
    alt Senha Inválida
        Auth-->>User: 401 Unauthorized (Mensagem genérica)
    else Senha Válida
        Auth->>Token: GerarToken(user)
        Note over Token: Cria JWT assinado<br>Expira em 1 hora
        Token-->>Auth: Retorna TokenString
        Auth-->>User: 200 OK (Token JWT)
    end
  ```
</details>

<details>
  <summary><b>O uso de DTOs (Data Transfer Objects)</b></summary>
  <p>Em vez de expor as entidades do banco de dados diretamente na API (como a classe <code>User</code>), o projeto utiliza DTOs específicos para cada requisição (ex: <code>LoginRequest</code> e <code>RegisterRequest</code>).</p>
  
  <b>1. Segurança (Proteção de Dados Sensíveis):</b><br>

  A entidade <code>User</code> possui a propriedade <code>PasswordHash</code>. Se ela fosse usada diretamente na API, haveria o risco de vazar o hash da senha em respostas. Os DTOs garantem que apenas os dados estritamente necessários (nome e senha) trafeguem na requisição.
  
  <b>2. Validação Isolada:</b><br>

  Os DTOs permitem aplicar regras de validação específicas (via Data Annotations) sem poluir a entidade de domínio. Por exemplo, o <code>RegisterRequest</code> exige senha mínima de 6 caracteres e pelo menos 1 número, enquanto o <code>LoginRequest</code> apenas exige que a senha não esteja vazia.
  
  <b>3. Flexibilidade:</b><br>

  Se houver qualquer alteração nas regras de transmissão do conteúdo do front-end, como novos requisitos para senhas, a alteração pode ser realizada apenas no DTO, sem a necessidade de alterar a tabela do banco de dados.
</details>

<details>
  <summary><b>Base de Dados</b></summary>
  <p>As consultas ao banco de dados <code>SQLite</code> são realizadas utilizando <i>LINQ</i> integrado ao <i>Entity Framework Core</i>. Essa abordagem permite expressar operações de consulta diretamente em <i>C#.</i></p>

  <b>1. SQLite</b>
  <p> Esse banco foi escolhido, principalmente pela sua leveza e portabilidade. Afinal, ao não exigir um servidor de banco de dados à parte, este banco permite que a plataforma armazene os dados localmente, com baixo custo operacional e de desempenho, além de facilitar a distribuição do projeto.</p>

  <b>2. Modelagem e Relacionamento entre Tabelas</b>
  <b>Diagrama de Relacionamento</b>
  <p>O banco possui três entidades principais: <code>User</code>, <code>Media</code> e <code>UserMedia</code>.</p>

<p>A tabela <code>Media</code> armazena o catálogo de obras cadastradas na plataforma, enquanto <code>UserMedia</code> representa a associação entre usuários e obras, armazenando informações individuais, como avaliações, opiniões e status.</p>

<p>Essa separação permite que diferentes usuários adicionem e avaliem a mesma obra sem duplicar suas informações cadastrais. O relacionamento é estabelecido por meio de chaves estrangeiras (<i>Foreign Keys</i>), que referenciam as chaves primárias (<i>Primary Keys</i>) das respectivas entidades.</p>

```mermaid
erDiagram
    User ||--o{ UserMedia : possui
    Media ||--o{ UserMedia : referencia

    User {
        int Id PK
    }

    Media {
        int Id PK
        string Name
        int Type
    }

    UserMedia {
        int Id PK
        int UserId FK
        int MediaId FK
        double Nota
        string Opiniao
        int Status
        datetime DataAssistiu
    }
```

<b>3. Exclusão em Cascata</b>

<p>Os relacionamentos configurados no <i>AppDbContext</i> utilizam o comportamento <code>DeleteBehavior.Cascade</code>. Isso significa que, ao excluir um usuário ou uma obra, os registros correspondentes em <code>UserMedia</code> (as avaliações dos usuários) também são removidos automaticamente pelo banco de dados, preservando a integridade referencial e evitando registros associados a entidades inexistentes.</p>

</details>

---
## Testes Unitários

O projeto atualmente conta com **70 testes unitários**, desenvolvidos com o framework **xUnit**, que abrangem as funcionalidades dos quatro principais Services: `MediaService`, `UserService`, `UserMediaService` e `PasswordService`.
Os testes foram elaborados para verificar tanto os fluxos de execução bem-sucedidos quanto os cenários de erro, incluindo:
- **Validação de dados:** verificação de campos obrigatórios, valores inválidos, notas fora do intervalo permitido e datas futuras.
- **Regras de negócio:** prevenção de registros duplicados e validação das operações de criação, atualização e exclusão.
- **Autorização:** verificação da propriedade dos registros, impedindo que usuários acessem ou modifiquem coleções pertencentes a outras contas.
- **Tratamento de exceções:** validação das respostas dos Services diante de identificadores inválidos, registros inexistentes e credenciais incorretas.
- **Segurança de senhas:** verificação da geração de hashes e da validação de senhas durante os processos de autenticação e alteração.
Para isolar os testes e evitar interferências entre execuções, foi implementada uma estrutura de banco de dados temporário utilizando **SQLite em memória**, com o auxílio do Entity Framework Core. Cada teste utiliza sua própria instância, que é descartada ao final da execução.
Também são utilizados os recursos `[Fact]` e `[Theory]` do xUnit, permitindo testar diferentes cenários e entradas para uma mesma funcionalidade.


---
## Roadmap

Existem muitas melhorias a serem feitas no projeto. Por isso, deixo aqui os próximos passos para tornar a plataforma e o projeto em si cada vez melhor:

### Próximos Passos
#### Prioridades

- **Deploy e CI/CD:** Configurar pipeline de CI/CD (GitHub Actions) para rodar testes e build.
#### Melhorias de UX:
- **Upload de Imagens:** Permitir que o usuário faça um upload de pôsteres ou capas das obras. 
- **Modo Escuro / Modo Claro:** Permitir ao usuário alternar entre o esquema de cores da plataforma. 
- **Sistema de Favoritos** Permitir ao usuário marcar obras como favoritas.
- **Lista de Desejos:** A API e o Banco de dados já possuem uma categoria de obras "Desejadas", mas estas não estão separadas das demais avaliações, assim, criar uma seção preparada para a lista de desejos.
#### Melhorias de Segurança:
- **Validação de Issuer e Audience:** Definir e validar emissor e audiência nos tokens JWT.
- **Refresh Token:** Implementar mecanismos de Refresh Token para a renovação segura da sessão JWT.
- **Rate Limiting:** Adicionar limitação de requisições na API para prevenir abusos.

---
## Licença

Este projeto está licenciado sob a **MIT License** – consulte o arquivo [LICENSE](LICENSE) para mais detalhes.

A licença MIT é uma licença permissiva e de código aberto que permite que qualquer pessoa utilize, copie, modifique, distribua e até mesmo utilize o código em projetos comerciais, desde que mantenham os créditos originais (aviso de copyright e a própria licença).

> **Nota:** Este projeto foi desenvolvido para fins educacionais e de portfólio. O código é fornecido "como está", sem garantias de qualquer tipo.

---

## Autor

**Ronaldo Allan**  
Desenvolvedor | C# / .NET | APIs REST & SQL 

[![LinkedIn](https://img.shields.io/badge/LinkedIn-0077B5?style=for-the-badge&logo=linkedin&logoColor=white)](https://www.linkedin.com/in/ronaldovrocha/)  [![GitHub](https://img.shields.io/badge/GitHub-100000?style=for-the-badge&logo=github&logoColor=white)](https://github.com/rallantro/)