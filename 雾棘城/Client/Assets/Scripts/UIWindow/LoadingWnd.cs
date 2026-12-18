using UnityEngine;
using UnityEngine.UI;

public class LoadingWnd : WindowRoot {
    public Text txtTips;
    public Image imgFG;
    public Image imgPoint;
    public Text txtPrg;

    private static readonly string[] LoadingTips = {
        "点击任务追踪，角色会自动前往对应的 NPC。",
        "普攻过程中连续点击攻击键，可以接续连招。",
        "施放霸体技能时，普通受击不会打断动作。",
        "强化装备前，可以查看所需材料和属性变化。",
        "进入副本会消耗体力，出发前记得查看余量。"
    };

    private int nextTipIndex;
    private float fgWidth;

    protected override void InitWnd() {
        base.InitWnd();

        fgWidth = imgFG.GetComponent<RectTransform>().sizeDelta.x;

        SetText(txtTips, LoadingTips[nextTipIndex]);
        nextTipIndex = (nextTipIndex + 1) % LoadingTips.Length;
        SetText(txtPrg, "0%");
        imgFG.fillAmount = 0;
        imgPoint.transform.localPosition = new Vector3(-545f, 0, 0);
    }

    public void SetProgress(float prg) {
        SetText(txtPrg, (int)(prg * 100) + "%");
        imgFG.fillAmount = prg;

        float posX = prg * fgWidth - 545;
        imgPoint.GetComponent<RectTransform>().anchoredPosition = new Vector2(posX, 0);
    }
}