# Sistema de Autenticação - Plataforma EAD

## Funcionalidades Implementadas

### 1. Cadastro de Usuários
- Rota: `/Account/Register`
- Campos:
  - Nome Completo
  - E-mail
  - Senha (mínimo 4 caracteres - **TOTALMENTE LIVRE**)
  - Confirmar Senha
- Validações automáticas
- Login automático após cadastro
- **Design moderno** com ícones e efeitos visuais

### 2. Login
- Rota: `/Account/Login`
- Campos:
  - E-mail
  - Senha
  - Lembrar-me (checkbox)
- Suporte a URL de retorno após login
- **Interface amigável** com gradientes e animações

### 3. Logout
- Logout seguro via POST
- Mensagem de confirmação

### 4. Interface
- Links de Login e Cadastro no menu superior com ícones
- Exibição do nome do usuário quando logado
- Botão de Logout no menu
- **Bootstrap Icons** integrado em toda a aplicação
- Alertas com ícones para mensagens de sucesso/erro

## Configuração

O sistema utiliza:
- **ASP.NET Core Identity** para autenticação
- **PostgreSQL** como banco de dados
- **Entity Framework Core** para acesso a dados
- **Bootstrap 5** para estilização
- **Bootstrap Icons** para ícones

### Requisitos de Senha (TOTALMENTE FLEXÍVEIS) ?

**A senha agora aceita QUALQUER caractere!**

- ? Mínimo 4 caracteres
- ? **NÃO requer** letra maiúscula
- ? **NÃO requer** letra minúscula
- ? **NÃO requer** números
- ? **NÃO requer** caracteres especiais

### Exemplos de Senhas Válidas:
- ? `1234` (só números)
- ? `abcd` (só letras minúsculas)
- ? `ABCD` (só letras maiúsculas)
- ? `teste` (letras minúsculas)
- ? `Test` (letras mistas)
- ? `@@@@` (só caracteres especiais)
- ? `senha123` (misto)
- ? `admin` (letras minúsculas)

**QUALQUER combinação com 4+ caracteres funciona!**

## Melhorias Visuais Implementadas

### Design das Páginas de Autenticação
- ? Cards com sombras e efeitos hover
- ?? Gradientes modernos nos botões (roxo/azul)
- ?? Ícones Bootstrap em todos os elementos
- ?? Layout responsivo e centralizado
- ?? Animações suaves em hover
- ?? Inputs com destaque ao focar
- ?? Indicadores visuais de segurança

### Menu de Navegação
- ?? Logo da plataforma com ícone
- ?? Ícones em cada item do menu
- ?? Ícone de perfil ao lado do nome do usuário
- ?? Ícone de logout

## Como Usar

1. Acesse a página inicial
2. Clique em "Cadastro" no menu superior
3. Preencha os dados (senha pode ser QUALQUER coisa com 4+ caracteres)
4. Você será automaticamente logado
5. Para sair, clique em "Logout"

## Arquivos Criados/Modificados

### Models
- `Models/ApplicationUser.cs` - Modelo de usuário
- `Models/ViewModels/LoginViewModel.cs` - ViewModel para login
- `Models/ViewModels/RegisterViewModel.cs` - ViewModel para registro (atualizado para 4 caracteres)

### Controllers
- `Controllers/AccountController.cs` - Controller de autenticação

### Views
- `Views/Account/Login.cshtml` - Página de login (redesenhada) ?
- `Views/Account/Register.cshtml` - Página de cadastro (redesenhada) ?
- `Views/Account/AccessDenied.cshtml` - Página de acesso negado (redesenhada) ?
- `Views/Shared/_Layout.cshtml` - Layout com ícones Bootstrap ?

### Configuração
- `Program.cs` - Configuração do Identity (senha TOTALMENTE flexível) ???
  - `RequireDigit = false`
  - `RequireLowercase = false`
  - `RequireUppercase = false` ? **CORRIGIDO!**
  - `RequireNonAlphanumeric = false`
  - `RequiredLength = 4`
- `Data/ApplicationDbContext.cs` - DbContext atualizado para Identity

### Migration
- Migration `AddIdentity` criada e aplicada ao banco de dados

## Cores e Estilo

- **Gradiente principal**: Roxo (#667eea) ? Violeta (#764ba2)
- **Cor primária**: Azul Bootstrap (#0d6efd)
- **Cards**: Bordas arredondadas (15px) com sombra
- **Botões**: Padding generoso, fonte em negrito
- **Animações**: Transformações suaves (0.3s)

## ?? IMPORTANTE - Reinicie a Aplicação

**Após as mudanças, você precisa:**
1. ?? Parar a aplicação se estiver rodando
2. ?? Reiniciar a aplicação
3. ? As novas configurações de senha serão aplicadas

**Agora você pode usar senhas simples como:**
- `1234`
- `teste`
- `admin`
- `abcd`
- Qualquer combinação com 4+ caracteres!
