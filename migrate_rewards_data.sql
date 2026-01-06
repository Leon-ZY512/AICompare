-- 迁移脚本：从CompareAIDB_Dev迁移用户和奖励数据到rewards_db
-- 请在执行前确保两个数据库都存在，并且rewards_db已经应用过Migration

-- 切换到rewards_db
USE rewards_db;

-- 首先确保reward_types表中有正确的数据
INSERT INTO reward_types (code, name, description, is_active, points)
VALUES 
    ('registration', '注册奖励', '新用户注册奖励积分', 1, 50),
    ('daily_checkin', '每日签到', '用户每日签到奖励积分', 1, 10),
    ('rating', '评分奖励', '用户对回复进行评分的奖励积分', 1, 5)
ON DUPLICATE KEY UPDATE 
    name = VALUES(name),
    description = VALUES(description),
    is_active = VALUES(is_active),
    points = VALUES(points);

-- 从CompareAIDB_Dev迁移用户数据到rewards_db
-- 注意：AspNetUsers表没有CreatedAt字段，使用CURRENT_TIMESTAMP作为替代
INSERT INTO users (id, username, email, created_at, is_active)
SELECT Id, UserName, Email, CURRENT_TIMESTAMP, EmailConfirmed
FROM CompareAIDB_Dev.AspNetUsers
ON DUPLICATE KEY UPDATE 
    username = VALUES(username),
    email = VALUES(email),
    is_active = VALUES(is_active);

-- 从CompareAIDB_Dev迁移奖励数据到rewards_db
-- 使用正确的表名：identity_user_reward
INSERT INTO rewards (user_id, points, type, description, created_at, is_active)
SELECT user_id, points, type, description, created_at, 1
FROM CompareAIDB_Dev.identity_user_reward
ON DUPLICATE KEY UPDATE 
    points = VALUES(points),
    description = VALUES(description),
    is_active = VALUES(is_active);

-- 更新rewards表中无效用户ID的记录
UPDATE rewards r
SET r.is_active = 0
WHERE NOT EXISTS (
    SELECT 1 FROM users u WHERE u.id = r.user_id
);

-- 验证迁移结果
SELECT 'Users count' AS Table_Info, COUNT(*) AS Record_Count FROM users
UNION ALL
SELECT 'Rewards count', COUNT(*) FROM rewards
UNION ALL
SELECT 'Active rewards count', COUNT(*) FROM rewards WHERE is_active = 1
UNION ALL
SELECT 'Reward types count', COUNT(*) FROM reward_types; 