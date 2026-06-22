<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master"
    AutoEventWireup="false" CodeFile="DefineGates.aspx.vb" Inherits="Admin_DefineGates" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:PageHeader ID="PageHeader1" runat="server" />
            <div class="Svpanel mb-0">
                <div class="row">
                    <div class="col-md-4">
                        <asp:Label ID="lblCompanyGroup" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,Groups %>"></asp:Label>
                        <asp:DropDownList ID="ddlCompanyGroup" runat="server" AppendDataBoundItems="true" AutoPostBack="true">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-4">
                        <asp:Label ID="lblBuilding" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,Building %>"></asp:Label>
                        <asp:DropDownList ID="ddlBuilding" runat="server" AppendDataBoundItems="true">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-4">
                        <asp:Label ID="lblNameEn" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, EnglishName %>"></asp:Label>
                        <asp:TextBox ID="txtEntryPoint" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-lg-12">
                        <ul class="list-inline btn-list-block-sub">

                            <li>
                                
                                    <a href="AddGates.aspx" class="btn-primary-sub Bt-Add add-bt-middle">
                                        <%= Resources.Strings.Add %>
                                    </a>
                               
                            </li>
                            <li>
                                <asp:Button ID="btnMultiDelete" runat="server" SkinID="Delete" Text="<%$ Resources:Strings,btnDelete %>" />
                            </li>
                            <li>
                                <asp:Button ID="btnSearch" runat="server" SkinID="Search" Text="<%$ Resources:Strings,btnSearch %>" />
                            </li>
                            <li>
                                <asp:Button ID="btnClear" runat="server" SkinID="Clear" Text="<%$ Resources:Strings,btnClear %>" />
                            </li>
                        </ul>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <div class="table-responsive coloricon visit-table-block">
                        <asp:GridView ID="gvGates" runat="server" AutoGenerateColumns="False" CssClass="mGrid" AllowSorting="true" Width="100%">
                            <Columns>
                                <asp:TemplateField meta:resourcekey="TemplateFieldResource1" HeaderStyle-Width="20px">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkGateID" Text=" " runat="server" />
                                        <asp:HiddenField ID="hfGateID" runat="server" Value='<%#Eval("GateID") %>' />

                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="80px">
                                    <ItemTemplate>
                                        <table cellpadding="1" cellspacing="1" border="0" class="icons-tables-tr">
                                            <tr>
                                                <td>
                                                    <div class="td-i1">
                                                        <asp:ImageButton ID="btnView" runat="server" ImageAlign="AbsMiddle" ImageUrl="~/UserControls/img/View.png" ToolTip="<%$ Resources:Strings,imgView %>" CommandName="View" CommandArgument='<%#Eval("GateID") %>' />
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="td-i1">
                                                        <asp:ImageButton ID="btnUpd" runat="server" ImageAlign="AbsMiddle" ImageUrl="~/UserControls/img/edit.png" ToolTip="<%$ Resources:Strings,imgEdit %>" CommandName="Upd" CommandArgument='<%#Eval("GateID") %>' />
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="td-i1">
                                                        <asp:ImageButton ID="btnDel" runat="server" ImageAlign="AbsMiddle" ImageUrl="~/UserControls/img/deleten.png" ToolTip="<%$ Resources:Strings,ImgDel %>" CommandName="Del" CommandArgument='<%#Eval("GateID") %>' />
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>

                                </asp:TemplateField>
                                <asp:BoundField DataField="GateName" meta:resourcekey="gvGateName" SortExpression="GateName" />
                                <asp:BoundField DataField="CompanyGroupName" meta:resourcekey="gvAdnocGroupName" SortExpression="CompanyGroupName" />
                                <asp:BoundField DataField="BuildingName" meta:resourcekey="gvBuildingName" SortExpression="BuildingName" />
                            </Columns>
                            <RowStyle CssClass="raw" />
                            <SelectedRowStyle BackColor="GrayText" />
                        </asp:GridView>
                        <asp:Repeater ID="rptPager" runat="server">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkPage" runat="server" CssClass="PagerStyler" Text='<%#Eval("Text") %>'
                                    CommandArgument='<%# Eval("Value") %>' Enabled='<%# Eval("Enabled") %>'></asp:LinkButton>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
