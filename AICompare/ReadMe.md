# AICompare 应用程序

## Google登录配置指南

要启用Google登录功能，请按照以下步骤操作：

### 1. 创建Google Cloud项目并获取凭据

1. 访问 [Google Cloud Console](https://console.cloud.google.com/)
2. 创建一个新项目或选择现有项目
3. 导航到 "API和服务" > "凭据"
4. 点击 "创建凭据" 并选择 "OAuth客户端ID"
5. 选择应用类型为 "Web应用程序"
6. 为凭据添加名称，如 "AICompare Web客户端"
7. 在 "已获授权的重定向URI" 部分，添加：
   - `https://localhost:7233/signin-google`（本地开发）
   - 以及您的生产环境URL（如适用）
8. 点击 "创建" 获取 ClientId 和 ClientSecret

### 2. 配置应用程序

1. 打开 `appsettings.json` 文件
2. 更新 Authentication 部分的 Google 配置：
   ```json
   "Authentication": {
     "Google": {
       "ClientId": "YOUR_GOOGLE_CLIENT_ID",
       "ClientSecret": "YOUR_GOOGLE_CLIENT_SECRET"
     }
   }
   ```
3. 替换 `YOUR_GOOGLE_CLIENT_ID` 和 `YOUR_GOOGLE_CLIENT_SECRET` 为您从Google Cloud Console获取的实际值
4. 如果使用开发和生产环境的不同配置，请确保在相应的 `appsettings.Development.json` 和生产环境配置文件中也配置这些值

### 3. 测试Google登录

1. 启动应用程序
2. 导航至登录或注册页面
3. 点击 "Continue with Google" 或 "Sign up with Google" 按钮
4. 您应该被重定向到Google的登录页面
5. 登录成功后，您将被重定向回应用程序

### 4. 故障排除

- 如果收到错误 "invalid_client"，请检查您的 ClientId 和 ClientSecret 是否输入正确
- 如果收到 "redirect_uri_mismatch" 错误，请确保您在Google Cloud Console中配置的重定向URI与应用程序使用的URI完全匹配
- 检查应用程序的端口号是否与重定向URI中的端口号一致

## 注意事项

- 不要将实际的 ClientId 和 ClientSecret 提交到版本控制系统
- 考虑使用用户机密或环境变量来存储这些敏感值
- 对于生产环境，请确保设置适当的域名和安全设置 