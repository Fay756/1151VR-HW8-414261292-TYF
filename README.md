操作方式：左右方向鍵移動，空白鍵跳躍，在過關畫面按滑鼠左鍵回到遊戲

遊戲功能：使用 Rigidbody2D和Collider2D移動、跳躍和平台碰撞，角色會依移動方向翻轉，移動時播放走路動畫，相機的 y 座標跟隨角色，碰到終點旗會切換到過關畫面，掉出地圖會重新開始

場景：GameScene、ClearScene切換

腳本：PlayerController.cs 負責角色移動、跳躍、動畫和過關判定，CameraController.cs 負責相機跟隨，ClearDirector.cs 負責從過關畫面返回遊戲

素材來源：貓咪為 pzUH 的 Cat & Dog Free Sprites（CC0），背景為 Kenney 素材，雲朵由 AI 協助繪製。
