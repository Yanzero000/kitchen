using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CuttingCounter : BaseCounter
{
    public static event EventHandler OnCut;

    [SerializeField] private CuttingRecipeListSO cuttingRecipeList;

    [SerializeField] private ProgressBarUI progressBarUI;

    [SerializeField] private CuttingCounterVisual cuttingCounterVisual;

    private int cuttingCount = 0;
    // 当前台面上这份食材需要切几刀，0 表示不可切
    private int cuttingCountMax = 0;
    private CuttingRecipe currentRecipe;

    public override void Interact(Player player)
    {
        if (player.IsHaveKitchenObject())
        {//玩家手上拿着食材
            if (IsHaveKitchenObject() == false)
            {//当前台面为空：放上去
                TransferKitchenObject(player, this);
                ResetCuttingState();
            }
            // 台面已有东西则不做处理
        }
        else
        {//玩家手上没有食材
            if (IsHaveKitchenObject())
            {//当前台面有东西：拿走
                TransferKitchenObject(this, player);
                ResetCuttingState();
            }
        }
    }

    /// <summary>
    /// 换上新食材后重置刀数，并立刻根据配方取到"需要切几刀"。
    /// 原实现只在 InteractOperate 里判断配方，且当食材不可切时什么都不发生，
    /// 玩家会误以为"切不动/没反应"。
    /// </summary>
    private void ResetCuttingState()
    {
        cuttingCount = 0;
        cuttingCountMax = 0;
        currentRecipe = null;
        progressBarUI.Hide();

        if (IsHaveKitchenObject() &&
            cuttingRecipeList.TryGetCuttingRecipe(GetKitchenObject().GetKitchenObjectSO(), out CuttingRecipe recipe))
        {
            currentRecipe = recipe;
            cuttingCountMax = recipe.cuttingCountMax;
        }
    }

    public override void InteractOperate(Player player)
    {
        if (!IsHaveKitchenObject()) return;

        // 菜已经切完（变成菜片），再按不会重复切
        if (currentRecipe == null || cuttingCount >= cuttingCountMax) return;

        Cut();

        progressBarUI.UpdateProgress((float)cuttingCount / cuttingCountMax);

        if (cuttingCount >= cuttingCountMax)
        {
            // 先缓存输出预制体：DestroyKitchenObject 之后台面上的 KitchenObjectSO 已经变了
            KitchenObjectSO output = currentRecipe.output;
            DestroyKitchenObject();
            CreateKitchenObject(output.prefab);
            currentRecipe = null;
            cuttingCountMax = 0;
            cuttingCount = 0;
        }
    }

    private void Cut()
    {
        OnCut?.Invoke(this, EventArgs.Empty);
        cuttingCount++;
        cuttingCounterVisual.PlayCut();
    }
    public new static void ClearStaticData()
    {
        OnCut = null;
    }
}
