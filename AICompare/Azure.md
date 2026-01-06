# Azure 部署指南

## 准备工作

已完成以下配置：
- 将应用程序从.NET 7升级到.NET 8
- 更新数据库连接字符串使用Azure MySQL数据库
- 配置Azure适配的web.config文件
- 优化MySQL连接配置，增加重试和错误处理

## Azure MySQL数据库信息

- 服务器名称: aicompare-server
- 数据库名称: aicompare-database
- 用户名: YOUR_USERNAME
- 密码: YOUR_PASSWORD
- 计算层: GeneralPurpose_Standard_D2ds_v4

## 部署步骤

### 1. 使用Visual Studio部署

1. 右击项目 -> 发布
2. 选择"Azure"作为目标
3. 选择"Azure App Service"
4. 登录到你的Azure账户
5. 创建新的App Service或选择现有的
6. 点击"发布"

### 2. 使用命令行部署

```bash
# 发布应用
dotnet publish -c Release

# 压缩发布的文件
cd bin/Release/net8.0/publish/
zip -r deploy.zip *

# 部署到Azure (需要安装Azure CLI并登录)
az webapp deployment source config-zip --name <your-app-name> --resource-group <your-resource-group> --src deploy.zip
```

### 3. 使用GitHub Actions部署

在项目根目录创建`.github/workflows/azure-webapps-dotnet.yml`文件，配置CI/CD流程。

## 数据库迁移

首次部署时需要确保数据库架构已创建：

```bash
# 使用EF Core CLI (需要先安装)
dotnet ef database update --connection "Server=aicompare-server.mysql.database.azure.com;Database=aicompare-database;User=YOUR_USERNAME;Password=YOUR_PASSWORD;SslMode=Required;"
```

## 故障排查

### 常见问题

1. **连接数据库失败**
   - 检查Azure MySQL服务器防火墙规则，确保允许Azure服务访问
   - 验证连接字符串是否正确

2. **应用程序启动失败**
   - 查看Azure App Service日志
   - 确保所有API密钥等配置信息已正确设置

### 查看日志

```bash
# 使用Azure CLI查看日志
az webapp log tail --name <your-app-name> --resource-group <your-resource-group>

# 或在Azure门户中查看
# Azure Portal -> App Service -> 监视 -> 日志流
```

## 安全注意事项

- 所有API密钥应该存储在Azure Key Vault或应用设置中，而不是配置文件里
- 确保SSL模式已启用
- 定期更新数据库密码

## 性能优化

- 考虑使用Azure CDN分发静态内容
- 配置应用程序缓存
- 监控应用程序性能，必要时调整App Service计划


dotnet publish -c Release -o publish
cd publish
zip -r ../app.zip .
cd ..
az webapp deploy --resource-group AI --name AICompare --src-path app.zip

az webapp log tail --name AICompare --resource-group AI
