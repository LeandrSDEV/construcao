# Guia de Deploy - Site Construção & Reparos

## Opções de Deploy

### 1. Deploy Local (Desenvolvimento)

**Pré-requisitos:**
- .NET 8.0 SDK instalado
- MySQL Server 8.0 instalado
- Git instalado

**Comandos:**
```bash
# Clonar o projeto
git clone [repositorio]
cd ConstructionWebsite

# Restaurar dependências
dotnet restore

# Configurar banco de dados
sudo mysql -e "CREATE DATABASE ConstructionWebsiteDB;"
sudo mysql -e "ALTER USER 'root'@'localhost' IDENTIFIED WITH mysql_native_password BY 'password';"

# Aplicar migrações
dotnet ef database update

# Executar aplicação
dotnet run --urls="http://0.0.0.0:5000"
```

### 2. Deploy em Servidor Linux (Ubuntu)

**Instalação do ambiente:**
```bash
# Instalar .NET Runtime
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
sudo apt-get update
sudo apt-get install -y aspnetcore-runtime-8.0

# Instalar MySQL
sudo apt-get install -y mysql-server

# Instalar Nginx (opcional)
sudo apt-get install -y nginx
```

**Publicar aplicação:**
```bash
# Build para produção
dotnet publish -c Release -o /var/www/constructionwebsite

# Configurar permissões
sudo chown -R www-data:www-data /var/www/constructionwebsite
sudo chmod -R 755 /var/www/constructionwebsite
```

**Configurar serviço systemd:**
```bash
sudo nano /etc/systemd/system/constructionwebsite.service
```

Conteúdo do arquivo:
```ini
[Unit]
Description=Construction Website
After=network.target

[Service]
Type=notify
ExecStart=/usr/bin/dotnet /var/www/constructionwebsite/ConstructionWebsite.dll
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=constructionwebsite
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=ASPNETCORE_URLS=http://localhost:5000

[Install]
WantedBy=multi-user.target
```

**Iniciar serviço:**
```bash
sudo systemctl enable constructionwebsite.service
sudo systemctl start constructionwebsite.service
sudo systemctl status constructionwebsite.service
```

### 3. Deploy com Docker

**Dockerfile:**
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ConstructionWebsite.csproj", "."]
RUN dotnet restore "./ConstructionWebsite.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "ConstructionWebsite.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ConstructionWebsite.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ConstructionWebsite.dll"]
```

**Docker Compose:**
```yaml
version: '3.8'
services:
  web:
    build: .
    ports:
      - "5000:80"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=Server=db;Database=ConstructionWebsiteDB;User=root;Password=password;
    depends_on:
      - db
  
  db:
    image: mysql:8.0
    environment:
      MYSQL_ROOT_PASSWORD: password
      MYSQL_DATABASE: ConstructionWebsiteDB
    ports:
      - "3306:3306"
    volumes:
      - mysql_data:/var/lib/mysql

volumes:
  mysql_data:
```

**Comandos Docker:**
```bash
# Build e executar
docker-compose up -d

# Aplicar migrações
docker-compose exec web dotnet ef database update
```

### 4. Deploy na Nuvem (Azure)

**Azure App Service:**
```bash
# Login no Azure
az login

# Criar resource group
az group create --name ConstructionWebsiteRG --location "East US"

# Criar App Service Plan
az appservice plan create --name ConstructionWebsitePlan --resource-group ConstructionWebsiteRG --sku B1 --is-linux

# Criar Web App
az webapp create --resource-group ConstructionWebsiteRG --plan ConstructionWebsitePlan --name construction-website --runtime "DOTNETCORE|8.0"

# Deploy
dotnet publish -c Release
cd bin/Release/net8.0/publish
zip -r ../deploy.zip .
az webapp deployment source config-zip --resource-group ConstructionWebsiteRG --name construction-website --src ../deploy.zip
```

**Configurar banco Azure MySQL:**
```bash
# Criar servidor MySQL
az mysql flexible-server create --resource-group ConstructionWebsiteRG --name constructiondb --admin-user adminuser --admin-password YourPassword123! --sku-name Standard_B1ms --tier Burstable --public-access 0.0.0.0

# Configurar connection string no App Service
az webapp config connection-string set --resource-group ConstructionWebsiteRG --name construction-website --settings DefaultConnection="Server=constructiondb.mysql.database.azure.com;Database=ConstructionWebsiteDB;User=adminuser;Password=YourPassword123!;SslMode=Required;" --connection-string-type MySql
```

## Configurações de Produção

### appsettings.Production.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ConstructionWebsiteDB;User=root;Password=SUA_SENHA_SEGURA;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "seudominio.com,www.seudominio.com"
}
```

### Nginx Configuration (opcional)
```nginx
server {
    listen 80;
    server_name seudominio.com www.seudominio.com;
    
    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

### SSL/HTTPS com Let's Encrypt
```bash
# Instalar Certbot
sudo apt install certbot python3-certbot-nginx

# Obter certificado
sudo certbot --nginx -d seudominio.com -d www.seudominio.com

# Renovação automática
sudo crontab -e
# Adicionar linha:
0 12 * * * /usr/bin/certbot renew --quiet
```

## Monitoramento e Logs

### Configurar Logs
```bash
# Ver logs do serviço
sudo journalctl -u constructionwebsite.service -f

# Logs da aplicação
tail -f /var/www/constructionwebsite/logs/app.log
```

### Backup Automático
```bash
#!/bin/bash
# backup.sh
DATE=$(date +%Y%m%d_%H%M%S)
mysqldump -u root -p ConstructionWebsiteDB > /backups/db_backup_$DATE.sql
find /backups -name "*.sql" -mtime +7 -delete
```

**Cron job para backup:**
```bash
sudo crontab -e
# Adicionar:
0 2 * * * /path/to/backup.sh
```

## Checklist de Deploy

### Antes do Deploy
- [ ] Testar aplicação localmente
- [ ] Verificar connection strings
- [ ] Configurar variáveis de ambiente
- [ ] Fazer backup do banco atual
- [ ] Testar migrações

### Durante o Deploy
- [ ] Fazer deploy em ambiente de staging primeiro
- [ ] Aplicar migrações
- [ ] Verificar logs de erro
- [ ] Testar funcionalidades críticas
- [ ] Verificar performance

### Após o Deploy
- [ ] Monitorar logs por 24h
- [ ] Verificar métricas de performance
- [ ] Testar formulário de contato
- [ ] Verificar SEO e meta tags
- [ ] Configurar monitoramento

## Troubleshooting

### Problemas Comuns

**Erro de conexão com banco:**
```bash
# Verificar status do MySQL
sudo systemctl status mysql

# Verificar connection string
grep -r "DefaultConnection" appsettings*.json
```

**Aplicação não inicia:**
```bash
# Verificar logs
sudo journalctl -u constructionwebsite.service --no-pager

# Verificar permissões
ls -la /var/www/constructionwebsite/
```

**Performance lenta:**
```bash
# Verificar uso de recursos
htop
iostat -x 1

# Verificar logs de query lenta do MySQL
sudo tail -f /var/log/mysql/mysql-slow.log
```

## Contato para Suporte

Para questões técnicas de deploy:
- **Email**: admin@construcao.com
- **Documentação**: Este arquivo
- **Logs**: Sempre incluir logs relevantes ao reportar problemas
