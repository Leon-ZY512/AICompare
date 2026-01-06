-- 本脚本用于从AICompare主应用数据库迁移数据到奖励微服务数据库
-- 运行前请确保已创建rewards_db数据库并应用EF Core迁移

-- 迁移用户数据
INSERT INTO rewards_db.users (id, username, email, created_at, is_active)
SELECT Id, UserName, Email, CreatedAt, EmailConfirmed
FROM aicompare_db.AspNetUsers;

-- 迁移积分数据
INSERT INTO rewards_db.rewards (user_id, points, type, description, created_at, is_active)
SELECT user_id, points, type, description, created_at, 1
FROM aicompare_db.identity_user_rewards;

-- 更新rewards表中无效用户ID的记录
UPDATE rewards_db.rewards r
SET r.is_active = 0
WHERE NOT EXISTS (
    SELECT 1 FROM rewards_db.users u WHERE u.id = r.user_id
);

-- 验证迁移结果
SELECT COUNT(*) AS UserCount FROM rewards_db.users;
SELECT COUNT(*) AS RewardCount FROM rewards_db.rewards;
SELECT COUNT(*) AS InactiveRewardCount FROM rewards_db.rewards WHERE is_active = 0;

-- 初始化reward_types表
INSERT INTO reward_types (code, name, points, description, is_active, default_points)
VALUES 
    ('registration', '注册奖励', 50, '新用户注册奖励积分', 1, 50),
    ('daily_checkin', '每日签到', 10, '用户每日签到奖励积分', 1, 10),
    ('rating', '评分奖励', 5, '用户对回复进行评分的奖励积分', 1, 5);

-- 查询确认数据
SELECT * FROM reward_types; 