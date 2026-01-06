-- 初始化reward_types表
INSERT INTO reward_types (code, name, description, is_active, points)
VALUES 
    ('registration', '注册奖励', '新用户注册奖励积分', 1, 50),
    ('daily_checkin', '每日签到', '用户每日签到奖励积分', 1, 10),
    ('rating', '评分奖励', '用户对回复进行评分的奖励积分', 1, 5);

-- 查询确认数据
SELECT * FROM reward_types; 