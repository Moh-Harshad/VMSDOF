<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Src="PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<%@ Control Language="VB" AutoEventWireup="false" CodeFile="SearchVisitorBook.ascx.vb"
    Inherits="UserControls_searchvisitBook" %>

<uc1:PageHeader ID="PageHeader1" runat="server" />
<asp:UpdatePanel ID="upSearch" runat="server">
    <ContentTemplate>
        <div class="Svpanel">
            <h3>
                <a data-toggle="collapse" href="#collapse1" class="collapse-link clearfix">
                    <span class="pull-left">
                        <asp:Label ID="lblSearchTitle" runat="server" meta:resourcekey="lblSearchTitle" Style="display: inline-block !important; margin: 0px !important;"
                            CssClass="accordionHeader"></asp:Label>
                    </span>
                    <span class="pull-right">
                        <i class="fa fa-angle-down"></i>
                    </span>
                </a>
            </h3>

            <div id="collapse1" class="collapse in">
                <div class="">
                    <div class="row">
                        <div class="col-md-3">
                            <div class="mar-y10 clearfix">
                                <asp:Label ID="lblNameAr" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, ArabicName %>"></asp:Label>
                                <asp:TextBox ID="txtArName" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="mar-y10 clearfix">
                                <asp:Label ID="lblNameEn" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, EnglishName %>"></asp:Label>
                                <asp:TextBox ID="txtEnName" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="mar-y10 clearfix">
                                <asp:Label ID="lblmobileno" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, MobileNo %>"></asp:Label>
                                <asp:TextBox ID="txtmobileno" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="mar-y10 clearfix">
                                <asp:Label ID="llbcardno" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, CardNo %>"></asp:Label>
                                <asp:TextBox ID="txtcardno" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3">
                            <div class="mar-y10 clearfix">
                                <asp:Label ID="lblcompany" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, Company %>"></asp:Label>
                                <asp:TextBox ID="txtCompany" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="mar-y10 clearfix">
                                <asp:Label ID="lblEmail" runat="server" Text="<%$Resources:Strings, Email %>"></asp:Label>
                                <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-3 padTop-y10">
                            <div class="">
                                <asp:Button ID="imgSave" CssClass="mart-5" runat="server" SkinID="Search" ToolTip="<%$ Resources:Strings,btnSearch %>" Text="<%$Resources:Strings, btnSearch %>" OnClientClick="CollapseOnClick();" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div>
            <div class="visit-table-block">
                <div class="table-responsive">
                    <asp:GridView ID="gvVisit" runat="server" AutoGenerateColumns="False" CssClass="mGrid" AllowSorting="true" Width="100%">
                        <Columns>
                            <asp:TemplateField HeaderText="#" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="20px">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex + 1%>
                                </ItemTemplate>
                                <HeaderStyle Width="20px" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="NameAr" SortExpression="NameAr" HeaderText="<%$Resources:Strings, ArabicName %>" />
                            <asp:BoundField DataField="NameEN" SortExpression="NameEN" HeaderText="<%$Resources:Strings, EnglishName %>" />
                            <asp:BoundField DataField="Sys_Email" SortExpression="Sys_Email" HeaderText="<%$Resources:Strings, Email %>" />
                            <asp:BoundField DataField="Sys_MobileNo" SortExpression="Sys_MobileNo" HeaderText="<%$Resources:Strings, MobileNo %>" />
                            <asp:BoundField DataField="IDN" SortExpression="IDN" HeaderText="<%$Resources:Strings, DocumentNo %>" />
                            <asp:BoundField DataField="SponsorName" SortExpression="SponsorName" HeaderText="<%$Resources:Strings, Company %>" />
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Image runat="server" ID="imgPhoto" CssClass="pro_img1"></asp:Image>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:Button ID="btnVisit" runat="server" meta:resourcekey="btnview" CommandName="ViewVisits" CommandArgument='<%#Eval("BookID") %>' SkinID="Show" />
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="no-notification">
                                <asp:Label ID="lblNoData" runat="server" Text="<%$ Resources:Strings,NoData %>"></asp:Label>
                            </div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                    <asp:Repeater ID="rptPager" runat="server">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkPage" runat="server" CssClass="PagerStyler" Text='<%#Eval("Text") %>' CommandArgument='<%# Eval("Value") %>' Enabled='<%# Eval("Enabled") %>' CommandName="Paging"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>

    </ContentTemplate>
</asp:UpdatePanel>

<script type="text/javascript">
    function CollapseOnload() {
        document.getElementById('collapse1').className = "panel-collapse collapse";
    }
    function CollapseOnClick() {
        document.getElementById('collapse1').className = "panel-collapse";

    }

</script>
