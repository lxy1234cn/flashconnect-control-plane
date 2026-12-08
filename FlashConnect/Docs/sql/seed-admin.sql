-- ============================================================
-- FlashConnect · 初始管理员账号
-- 数据库：<DB_NAME>
-- 执行时机：建表完成后首次运行
-- 密码哈希：使用 MD5(你的密码) 生成，32 位大写十六进制
-- ============================================================

IF NOT EXISTS (SELECT 1 FROM [AccountTable] WHERE [id] = '1234567')
BEGIN
    INSERT INTO [AccountTable] (
        [id],
        [accountName],
        [passwordHash],
        [role],
        [email],
        [Status],
        [RegisterTime],
        [isDelete]
    )
    VALUES (
        '1234567',                                             -- id（PK，手动分配）
        'Admin',                                               -- accountName
        '<MD5_HASH>',                                          -- passwordHash（替换为自己的 MD5，大写）
        'admin',                                               -- role
        'admin@example.com',                                   -- email
        'active',                                              -- Status
        GETDATE(),                                             -- RegisterTime
        0                                                      -- isDelete
    );
END
GO
