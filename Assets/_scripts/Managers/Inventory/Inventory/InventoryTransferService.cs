using UnityEngine;

/// <summary>Nơi duy nhất chứa luật kéo thả / chuyển item giữa hai ô.</summary>
public static class InventoryTransferService
{
    /// <param name="amount">Số lượng muốn chuyển (mặc định: cả stack). Nhỏ hơn stack = chia stack.</param>
    public static bool TransferItem(Inventory source, int sourceIndex, Inventory target, int targetIndex, int amount = int.MaxValue)
    {
        if (source == null || target == null) return false;
        if (!source.IsValidIndex(sourceIndex) || !target.IsValidIndex(targetIndex)) return false;
        if (source == target && sourceIndex == targetIndex) return false;          // nguồn trùng đích

        ItemInstance s = source.GetItemAt(sourceIndex);
        if (s == null || s.Definition == null) return false;                       // ô nguồn rỗng
        ItemInstance d = target.GetItemAt(targetIndex);

        bool cross = source != target;
        int move = Mathf.Clamp(amount, 1, s.Stack);

        // --- Ô đích trống: chuyển sang
        if (d == null)
        {
            if (!target.CanPlace(targetIndex, s)) return false;
            if (cross) move = Mathf.Min(move, target.GetAddableAmount(s.Definition));
            if (move <= 0) return false;

            if (move >= s.Stack)
            {
                source.SetSlot(sourceIndex, null);
                target.SetSlot(targetIndex, s);
            }
            else
            {
                target.SetSlot(targetIndex, s.Split(move));
                source.NotifyChanged(sourceIndex);
            }
            return true;
        }

        // --- Cùng loại và stack được: gộp tới MaxStack, phần dư ở lại nguồn
        if (d.CanStackWith(s))
        {
            int room = d.FreeSpace;
            if (cross) room = Mathf.Min(room, target.GetAddableAmount(s.Definition));
            int moved = Mathf.Min(move, room);
            if (moved <= 0) return false;

            d.SetStack(d.Stack + moved);
            s.SetStack(s.Stack - moved);
            if (s.Stack <= 0) source.SetSlot(sourceIndex, null);
            else source.NotifyChanged(sourceIndex);
            target.NotifyChanged(targetIndex);
            return true;
        }

        // --- Khác loại: hoán đổi (chỉ hoán đổi khi kéo cả stack)
        if (move < s.Stack) return false;
        if (!target.CanPlace(targetIndex, s) || !source.CanPlace(sourceIndex, d)) return false;
        if (cross)
        {
            float sw = s.GetTotalWeight();
            float dw = d.GetTotalWeight();
            if (target.WouldExceedWeight(sw - dw)) return false;
            if (source.WouldExceedWeight(dw - sw)) return false;
        }
        source.SetSlot(sourceIndex, d);
        target.SetSlot(targetIndex, s);
        return true;
    }

    /// <summary>Chuyển nhanh (chuột phải): nhét vào ô phù hợp đầu tiên của inventory kia.</summary>
    public static bool QuickTransfer(Inventory source, int sourceIndex, Inventory target)
    {
        if (source == null || target == null || source == target) return false;
        ItemInstance s = source.GetItemAt(sourceIndex);
        if (s == null || s.Definition == null) return false;

        int before = s.Stack;
        int leftover = target.AddItem(s);           // AddItem trừ phần đã nhét khỏi s.Stack
        if (leftover == before) return false;       // không nhét được gì

        if (leftover <= 0) source.SetSlot(sourceIndex, null);
        else source.NotifyChanged(sourceIndex);
        return true;
    }
}
