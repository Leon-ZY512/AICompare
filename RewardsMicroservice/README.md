# 奖励微服务 (Rewards Microservice)

这个微服务负责处理AICompare应用中的所有奖励相关功能，包括：

- 用户积分管理
- 签到奖励
- 评分奖励
- 积分历史记录

## 项目结构

```
RewardsMicroservice/
│
├── src/
│   ├── Rewards.API/            # API层，包含控制器和端点
│   ├── Rewards.Domain/         # 领域层，包含实体和业务逻辑
│   └── Rewards.Infrastructure/ # 基础设施层，包含数据访问和外部服务集成
│
└── tests/                      # 测试项目
```

## 数据库结构

奖励微服务使用独立的数据库，主要包含以下表：

- `rewards`: 存储用户积分记录
- `reward_types`: 存储不同类型的奖励（签到、评分等）

## API 端点

- `GET /api/rewards/{userId}` - 获取用户总积分
- `GET /api/rewards/{userId}/history` - 获取用户积分历史
- `POST /api/rewards/{userId}` - 为用户添加积分
- `GET /api/rewards/{userId}/checkin` - 检查用户今天是否已签到
- `POST /api/rewards/{userId}/checkin` - 用户签到并获取积分

## 与主应用集成

主应用通过HTTP API调用与奖励微服务通信，需要在主应用中移除现有的奖励逻辑并替换为API调用。 