<%@ Control Language="VB" AutoEventWireup="false" CodeFile="NewTop.ascx.vb" Inherits="UserControls_NewTop" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<script type="text/javascript">
    function OnClientMouseOverHandler(sender, eventArgs) {
        //if (eventArgs.get_item().get_parent() == sender) {
            sender.set_clicked(false);
        //}
    }
    function openMenu(itemText) {
        $find("RadMenu1").findItemByText(itemText).open();
    }
    function OnClientItemClicking(sender, args) {
        if (args.get_item().get_items().get_count() != 0 && args.get_item().get_level() == 0) {
            args.set_cancel(true); // Cancel the event
        }
    }
</script>
<Telerik:RadMenu ID="rpbMenu" class="nav navbar-nav" runat="server" Width="100%" Style="z-index: inherit !important;" ClickToOpen="true" OnClientMouseOver="OnClientMouseOverHandler">
</Telerik:RadMenu>


<%--<%elerik:RadMenu ID ="adMenu1" class="nav navbar-nav" runat="server" Width="100%" Style="z-index: inherit !important;" ClickToOpen="true" OnClientMouseOver="OnClientMouseOverHandler">
</Telerik:RadMenu> ---%>