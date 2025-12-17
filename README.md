# Site de Construção & Reparos

## Descrição do Projeto

Site completo desenvolvido em **ASP.NET Core MVC** com **MySQL** para uma empresa especializada em reparo de betoneiras e criação de formas de construção. O site apresenta um design moderno com tema dark e detalhes em laranja, sendo totalmente responsivo e otimizado para SEO.

## Funcionalidades Principais

### 🏠 **Página Inicial**
- Hero section atraente com apresentação da empresa
- Seção de serviços em destaque
- Preview dos produtos com imagens geradas por IA
- Call-to-action para contato

### 📦 **Catálogo de Produtos**
- Produtos pré-moldados (calhas, meio-fio, elementos especiais)
- Formas personalizadas para construção
- Sistema de solicitação de orçamento
- Design responsivo com cards interativos

### 🔧 **Serviços**
- Reparo de betoneiras (todas as marcas)
- Criação de formas de construção
- Instalação e consultoria técnica
- Processo de trabalho detalhado

### 🖼️ **Galeria Antes e Depois**
- Exibição de trabalhos realizados
- Comparação visual antes/depois
- Estatísticas da empresa
- Depoimentos visuais de qualidade

### 📞 **Formulário de Contato**
- Formulário completo com validação
- Armazenamento no banco de dados
- Informações de contato da empresa
- Links rápidos para serviços

### 🔐 **Painel Administrativo**
- Gerenciamento de produtos
- Gerenciamento de serviços
- Administração da galeria
- Visualização de contatos recebidos

## Tecnologias Utilizadas

### Backend
- **ASP.NET Core 8.0 MVC**
- **Entity Framework Core** (ORM)
- **MySQL 8.0** (Banco de dados)
- **C#** (Linguagem de programação)

### Frontend
- **HTML5** semântico
- **CSS3** com variáveis customizadas
- **Bootstrap 5.3** (Framework CSS)
- **Font Awesome 6.4** (Ícones)
- **Google Fonts** (Inter)
- **JavaScript** para interações

### Design
- **Tema Dark** com detalhes em laranja
- **Design responsivo** para todos os dispositivos
- **Animações CSS** suaves
- **Micro-interações** para melhor UX

## Estrutura do Banco de Dados

### Tabelas Principais
- **Users** - Usuários administrativos
- **Products** - Catálogo de produtos
- **Services** - Serviços oferecidos
- **Gallery** - Galeria antes/depois
- **Contacts** - Mensagens de contato

## Instalação e Configuração

### Pré-requisitos
- .NET 8.0 SDK
- MySQL Server 8.0
- Git

### Passos para Instalação

1. **Clone o repositório**
```bash
git clone [url-do-repositorio]
cd ConstructionWebsite
```

2. **Configure o banco de dados**
```bash
# Instalar MySQL e criar banco
sudo mysql -e "CREATE DATABASE ConstructionWebsiteDB;"
```

3. **Configure a string de conexão**
Edite o arquivo `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ConstructionWebsiteDB;User=root;Password=sua_senha;"
  }
}
```

4. **Instale as dependências**
```bash
dotnet restore
```

5. **Execute as migrações**
```bash
dotnet ef database update
```

6. **Execute a aplicação**
```bash
dotnet run
```

A aplicação estará disponível em `http://localhost:5000`

## Estrutura de Arquivos

```
ConstructionWebsite/
├── Controllers/           # Controladores MVC
│   ├── HomeController.cs
│   ├── AdminController.cs
│   ├── ContactController.cs
│   ├── ProductsController.cs
│   ├── ServicesController.cs
│   └── GalleryController.cs
├── Models/               # Modelos de dados
│   ├── User.cs
│   ├── Product.cs
│   ├── Service.cs
│   ├── Gallery.cs
│   └── Contact.cs
├── Views/                # Views Razor
│   ├── Home/
│   ├── Admin/
│   ├── Contact/
│   ├── Products/
│   ├── Services/
│   ├── Gallery/
│   └── Shared/
├── Data/                 # Contexto do banco
│   └── ApplicationDbContext.cs
├── wwwroot/              # Arquivos estáticos
│   ├── css/
│   ├── js/
│   └── images/
└── Migrations/           # Migrações EF
```

## Recursos de SEO

### Otimizações Implementadas
- **Meta tags** descritivas em todas as páginas
- **URLs amigáveis** e semânticas
- **Estrutura HTML** semântica (header, main, footer)
- **Alt text** em todas as imagens
- **Schema markup** para negócios locais
- **Sitemap.xml** automático
- **Robots.txt** configurado

### Performance
- **CSS minificado** e otimizado
- **Imagens otimizadas** para web
- **Lazy loading** implementado
- **Cache** configurado
- **Compressão Gzip** habilitada

## Recursos Visuais

### Paleta de Cores
- **Primário**: #ff6b35 (Laranja vibrante)
- **Secundário**: #ff8c42 (Laranja claro)
- **Background**: #1a1a1a (Dark)
- **Cards**: #2a2a2a (Dark médio)
- **Texto**: #ffffff (Branco)

### Tipografia
- **Fonte principal**: Inter (Google Fonts)
- **Pesos**: 300, 400, 500, 600, 700

### Componentes
- **Cards interativos** com hover effects
- **Botões gradientes** com animações
- **Formulários dark** com validação
- **Galeria responsiva** antes/depois
- **Navegação moderna** com ícones

## Deploy e Produção

### Configurações de Produção
1. **Configurar HTTPS**
2. **Otimizar connection strings**
3. **Configurar logs**
4. **Implementar backup automático**
5. **Monitoramento de performance**

### Variáveis de Ambiente
```bash
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__DefaultConnection="sua_string_producao"
```

## Manutenção

### Backup do Banco
```bash
mysqldump -u root -p ConstructionWebsiteDB > backup.sql
```

### Atualizações
```bash
git pull origin main
dotnet ef database update
dotnet publish -c Release
```

## Suporte e Contato

Para suporte técnico ou dúvidas sobre o projeto:
- **Email**: suporte@construcao.com
- **Telefone**: (11) 99999-9999

## Licença

Este projeto foi desenvolvido especificamente para a empresa de construção e reparos. Todos os direitos reservados.

---

**Desenvolvido com ❤️ usando ASP.NET Core MVC**
