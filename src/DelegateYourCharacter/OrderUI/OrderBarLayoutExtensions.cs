using System.Collections.Generic;
using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;
using Bannerlord.UIExtenderEx.Prefabs2;
using Bannerlord.UIExtenderEx.ViewModels;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order;
using PrefabSetAttr = Bannerlord.UIExtenderEx.Prefabs2.PrefabExtensionSetAttributePatch;

namespace DelegateYourCharacter.OrderUI
{
    [PrefabExtension("OrderBar", "descendant::ListPanel[@DataSource='{OrderSets}']")]
    public sealed class OrderBarListLayoutPatch : PrefabSetAttr
    {
        public override List<Attribute> Attributes => new List<Attribute>
        {
            new Attribute("MarginTop", "20"),
            new Attribute("VerticalAlignment", "Center")
        };
    }

    [PrefabExtension("OrderBar", "descendant::ListPanel[@DataSource='{OrderSets}']/ItemTemplate/OrderSetBar")]
    public sealed class OrderBarItemSpacingPatch : PrefabSetAttr
    {
        public override List<Attribute> Attributes => new List<Attribute>
        {
            new Attribute("MarginBottom", "4")
        };
    }

    [PrefabExtension("OrderSetBar", "descendant::Widget[@MarginLeft='115']")]
    public sealed class OrderSetBarSubmenuPatch : CustomPatch<XmlNode>
    {
        public override string Id => "DelegateYourCharacter_OrderSetBarSubmenu";

        public override void Apply(XmlNode node)
        {
            if (!(node is XmlElement element))
                return;

            element.SetAttribute("IsVisible", "@IsSelectedTop");

            if (element.CloneNode(true) is XmlElement bottomElement)
            {
                bottomElement.SetAttribute("IsVisible", "@IsSelectedBottom");
                bottomElement.SetAttribute("VerticalAlignment", "Bottom");
                element.ParentNode?.InsertAfter(bottomElement, element);
            }
        }
    }

    [ViewModelMixin]
    public sealed class OrderSetVMMixin : BaseViewModelMixin<OrderSetVM>
    {
        public OrderSetVMMixin(OrderSetVM vm) : base(vm)
        {
        }

        internal static bool UsesBottomSubmenu(OrderSetVM vm) =>
            vm?.OrderSet is PlayerFormationVisualOrderSet || vm?.OrderSet is BattleSpeedVisualOrderSet;

        [DataSourceProperty]
        public bool IsSelectedTop
        {
            get =>
                ViewModel != null &&
                ViewModel.IsSelected &&
                !UsesBottomSubmenu(ViewModel);
            set { }
        }

        [DataSourceProperty]
        public bool IsSelectedBottom
        {
            get =>
                ViewModel != null &&
                ViewModel.IsSelected &&
                UsesBottomSubmenu(ViewModel);
            set { }
        }
    }
}
