using UnityEngine;
using DeliveryKing.AI;
using DeliveryKing.Core;
using DeliveryKing.Data;
using DeliveryKing.Entities;

namespace DeliveryKing.UI
{
    /// <summary>
    /// IMGUI 기반 HUD — TMP/Canvas 셋업 없이 어떤 환경에서도 한글 표시 가능.
    /// 학생이 익숙해진 뒤 Canvas/TMP UI 로 교체해도 OK.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private OrderManager orderManager;
        [SerializeField] private DeliveryRider rider;
        [SerializeField] private RiderAI ai;

        private GUIStyle hudStyle, scoreStyle, smallStyle, panelStyle, buttonStyle, titleStyle;
        private Texture2D bgDark, bgPrimary, bgPanel;

        private void Awake()
        {
            bgDark    = MakeTex(new Color(0.07f, 0.10f, 0.18f, 0.92f));
            bgPrimary = MakeTex(new Color(0.90f, 0.22f, 0.27f, 1f));
            bgPanel   = MakeTex(new Color(0f, 0f, 0f, 0.55f));
        }

        private void EnsureStyles()
        {
            if (hudStyle != null) return;
            hudStyle    = new GUIStyle(GUI.skin.label) { fontSize = 18, normal = { textColor = Color.white } };
            scoreStyle  = new GUIStyle(GUI.skin.label) { fontSize = 28, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            smallStyle  = new GUIStyle(GUI.skin.label) { fontSize = 13, normal = { textColor = new Color(0.85f, 0.85f, 0.95f) } };
            titleStyle  = new GUIStyle(GUI.skin.label) { fontSize = 36, fontStyle = FontStyle.Bold,
                                                         alignment = TextAnchor.MiddleCenter,
                                                         normal = { textColor = Color.white } };
            panelStyle  = new GUIStyle(GUI.skin.box)   { normal = { background = bgDark, textColor = Color.white },
                                                         padding = new RectOffset(14, 14, 10, 10), fontSize = 14 };
            buttonStyle = new GUIStyle(GUI.skin.button){ fontSize = 16, fontStyle = FontStyle.Bold,
                                                         normal = { background = bgPrimary, textColor = Color.white },
                                                         hover = { background = bgPrimary, textColor = Color.white },
                                                         padding = new RectOffset(20, 20, 10, 10) };
        }

        private void OnGUI()
        {
            EnsureStyles();
            var gm = GameManager.Instance;
            if (gm == null) return;

            DrawTopBar(gm);
            DrawAlgorithmPanel(gm);
            DrawOrderList();
            if (gm.CurrentState == GameManager.State.GameOver) DrawGameOver(gm);
        }

        private void DrawTopBar(GameManager gm)
        {
            // 좌상단: 시간 + 점수
            GUI.DrawTexture(new Rect(10, 10, 320, 90), bgDark);
            int t = Mathf.CeilToInt(gm.RemainingTime);
            string time = $"{t / 60:00}:{t % 60:00}";
            GUI.Label(new Rect(24, 18, 200, 30), "⏱  남은 시간", smallStyle);
            GUI.Label(new Rect(24, 42, 200, 40), time, scoreStyle);

            GUI.Label(new Rect(180, 18, 140, 30), "⭐  점수", smallStyle);
            GUI.Label(new Rect(180, 42, 140, 40), $"{gm.Score}", scoreStyle);

            // 우상단: 배달 카운트
            float w = Screen.width;
            GUI.DrawTexture(new Rect(w - 250, 10, 240, 90), bgDark);
            GUI.Label(new Rect(w - 234, 18, 220, 30), "📦  완료 / 만료", smallStyle);
            GUI.Label(new Rect(w - 234, 42, 220, 40), $"{gm.CompletedOrders}  /  {gm.ExpiredOrders}", scoreStyle);
        }

        private void DrawAlgorithmPanel(GameManager gm)
        {
            float w = Screen.width;
            float h = Screen.height;
            GUI.DrawTexture(new Rect(10, h - 90, 380, 80), bgDark);
            string algoName = rider != null && rider.Pathfinder != null
                ? rider.Pathfinder.AlgorithmName : "—";
            string aiState = ai != null ? ai.State.ToString() : "—";
            GUI.Label(new Rect(24, h - 82, 360, 28), $"🧭  알고리즘: {algoName}", hudStyle);
            GUI.Label(new Rect(24, h - 54, 360, 22), $"🤖  AI 상태: {aiState}", smallStyle);

            if (GUI.Button(new Rect(260, h - 80, 120, 60), "알고리즘\n전환", buttonStyle))
                ToggleAlgorithm();
        }

        private void DrawOrderList()
        {
            if (orderManager == null) return;
            float w = Screen.width, h = Screen.height;
            float panelW = 320f;
            float x = w - panelW - 10;
            float y = h - 230;
            int count = orderManager.Orders.Count;
            GUI.DrawTexture(new Rect(x, y, panelW, 220), bgDark);
            GUI.Label(new Rect(x + 14, y + 8, panelW - 20, 26), $"📋  활성 주문 ({count})", hudStyle);

            int row = 0;
            foreach (var o in orderManager.Orders)
            {
                if (row >= 5) break;
                float ry = y + 38 + row * 35;
                Color c = StateColor(o.State);
                GUI.DrawTexture(new Rect(x + 14, ry, 10, 28), MakeTex(c));
                string state = StateKorean(o.State);
                float rem = o.DeadlineTime - Time.time;
                GUI.Label(new Rect(x + 32, ry - 2, panelW - 40, 18), $"{o.Label}", smallStyle);
                GUI.Label(new Rect(x + 32, ry + 14, panelW - 40, 18),
                          $"{state}  ·  남은 {Mathf.Max(0, Mathf.CeilToInt(rem))}s", smallStyle);
                row++;
            }
        }

        private void DrawGameOver(GameManager gm)
        {
            float w = Screen.width, h = Screen.height;
            // 어두운 오버레이
            GUI.DrawTexture(new Rect(0, 0, w, h), bgPanel);
            // 가운데 패널
            float pw = 480, ph = 360;
            float px = (w - pw) * 0.5f, py = (h - ph) * 0.5f;
            GUI.DrawTexture(new Rect(px, py, pw, ph), bgDark);
            // 상단 코랄 바
            GUI.DrawTexture(new Rect(px, py, pw, 8), bgPrimary);
            GUI.Label(new Rect(px, py + 24, pw, 50), "게임 종료", titleStyle);
            GUI.Label(new Rect(px, py + 80, pw, 30),
                      $"최종 점수: {gm.Score}",
                      new GUIStyle(scoreStyle) { alignment = TextAnchor.MiddleCenter });

            float ly = py + 140;
            DrawStat(px + 60, ly,      "완료 배달", $"{gm.CompletedOrders}");
            DrawStat(px + 60, ly + 50, "만료 주문", $"{gm.ExpiredOrders}");
            DrawStat(px + 60, ly + 100, "사용 알고리즘", rider?.Pathfinder?.AlgorithmName ?? "—");

            if (GUI.Button(new Rect(px + (pw - 200) / 2, py + ph - 70, 200, 50), "다시 시작", buttonStyle))
                gm.RestartGame();
        }

        private void DrawStat(float x, float y, string label, string value)
        {
            GUI.Label(new Rect(x, y, 200, 24), label, smallStyle);
            GUI.Label(new Rect(x + 220, y, 200, 24), value,
                      new GUIStyle(hudStyle) { fontStyle = FontStyle.Bold });
        }

        private void ToggleAlgorithm()
        {
            if (rider == null) return;
            var cur = rider.Pathfinder;
            rider.Pathfinder = cur is Pathfinding.AStarPathfinder
                ? (Pathfinding.IPathfinder)new Pathfinding.DijkstraPathfinder()
                : new Pathfinding.AStarPathfinder();
        }

        private static Color StateColor(Order.OrderState s) => s switch
        {
            Order.OrderState.Pending   => new Color(0.7f, 0.7f, 0.7f),
            Order.OrderState.Assigned  => new Color(1.0f, 0.6f, 0.2f),
            Order.OrderState.PickedUp  => new Color(0.96f, 0.76f, 0.05f),
            Order.OrderState.Delivered => new Color(0.2f, 0.85f, 0.4f),
            Order.OrderState.Expired   => new Color(0.9f, 0.2f, 0.2f),
            _ => Color.white,
        };

        private static string StateKorean(Order.OrderState s) => s switch
        {
            Order.OrderState.Pending   => "대기 중",
            Order.OrderState.Assigned  => "픽업 가는 중",
            Order.OrderState.PickedUp  => "배달 중",
            Order.OrderState.Delivered => "완료",
            Order.OrderState.Expired   => "만료",
            _ => "?",
        };

        private static Texture2D MakeTex(Color c)
        {
            var t = new Texture2D(1, 1);
            t.SetPixel(0, 0, c);
            t.Apply();
            return t;
        }
    }
}
