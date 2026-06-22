<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="DefineBuildings.aspx.vb" Inherits="Admin_DefineBuildings" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<%@ Import Namespace="SmartV.UTILITIES" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:PageHeader ID="PageHeader1" runat="server" />


            <div class="Svpanel mb-0">
                <!--
                <div class="row">
                    <div class="col-md-3">
                        <asp:Label ID="lblLegendtxt" runat="server" CssClass="newHeaderPagetxt" meta:resourcekey="lblLegendtxt"></asp:Label>
                    </div>
                </div>
                -->
                <div class="row">
                    <div class="col-md-3">
                        <asp:Label ID="lblGroupName" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,Groups %>"></asp:Label>
                        <asp:DropDownList ID="ddlCompanyGroup" runat="server" AppendDataBoundItems="true">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblNameEn" runat="server" CssClass="normaltxt" Text="<%$ Resources:Strings,EnglishName %>"></asp:Label>
                        <asp:TextBox ID="txtSearchNameEn" runat="server" TabIndex="1" CssClass="txtbox"></asp:TextBox>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblNameAr" runat="server" CssClass="normaltxt" Text="<%$ Resources:Strings,ArabicName %>"></asp:Label>
                        <asp:TextBox ID="txtNameAr" runat="server" TabIndex="1" CssClass="txtbox"></asp:TextBox>
                    </div>
                    <div class="col-md-3 mar-35">
                        <asp:Label ID="Label4" runat="server" Text=""> &nbsp;</asp:Label>
                        <asp:CheckBox ID="chkSearchActive" runat="server" Checked="True" CssClass="Profiletitletxt" TabIndex="1" Text="<%$ Resources:Strings,Active %>" />
                    </div>
                     <div class="col-lg-12">
                        <ul class="list-inline btn-list-block-sub">

                            <li>
                               <a href="AddBuildings.aspx" class="btn-primary-sub Bt-Add add-bt-middle">
                                <%= Resources.Strings.Add %>
                               </a>

                            </li>
                            <li>
                                <asp:Button ID="lnkDelete" runat="server" SkinID="Delete" Text="<%$ Resources:Strings,btnDelete %>" />


                            </li>
                            <li>
                                <asp:Button ID="btnSearch" runat="server" SkinID="Search" Text="<%$ Resources:Strings,btnSearch %>" />
                            </li>
                            <li>
                                <asp:Button ID="btnClear" runat="server" SkinID="Clear" Text="<%$ Resources:Strings,btnClear %>" />
                            </li>
                        </ul>
                    </div>
                 
                    <div class="col-md-3">
                        <!--
                        <a href="AddBuildings2.aspx" title="<%=Resources.Strings.lblAddH %>">
                            <img src="../Images/Icons/add_project.png" />
                        </a>
                        
                        <asp:LinkButton ID="lnkDelete2" runat="server" ToolTip="<%$ Resources:Strings,btnMDelete %>">
                            <img src="../Images/Icons/deleteallo.png" />                            
                        </asp:LinkButton>
                        -->
                    </div>
                  <!--
                    <div class="col-md-3">
                        <asp:ImageButton ID="imgSearch2" runat="server" ImageUrl="~/Images/Icons/Search1.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,imgSearch %>" />
                        <asp:ImageButton ID="imgClear2" runat="server" ImageUrl="~/Images/Icons/close.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,imgClear %>" />
                    </div>
                    -->
                </div>
            </div>

            <div class="row">
                <div class="col-md-12">
                    <div class="table-responsive coloricon visit-table-block">
                        <asp:GridView ID="gvBuildings" runat="server" AllowPaging="True" AllowSorting="True" SelectedRowStyle-BackColor="GrayText" AutoGenerateColumns="False" CssClass="mGrid" RowStyle-CssClass="raw" Width="100%" >
                            <PagerSettings Position="TopAndBottom" />
                            <PagerStyle CssClass="pgr" />
                            <AlternatingRowStyle CssClass="alt" />
                            <Columns>
                                <asp:TemplateField HeaderStyle-Width="20px">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkBuilding" Text=" " runat="server" />
                                    </ItemTemplate>
                                    <HeaderStyle Width="20px" />
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="80px">
                                    <ItemTemplate>
                                        <table cellpadding="1" cellspacing="1" border="0" class="icons-tables-tr">
                                            <tr>
                                                <td>
                                                    <div class="td-i1">
                                                        <asp:ImageButton ID="imgViewData" runat="server" ImageAlign="AbsMiddle" ImageUrl="~/UserControls/img/View.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,imgView %>" CommandName="View" CommandArgument='<%#Eval("ID") %>'/>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="td-i1">
                                                        <asp:ImageButton ID="imgEdit" runat="server" ImageAlign="AbsMiddle" ImageUrl="~/UserControls/img/edit.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,imgEdit %>" CommandName="Upd" CommandArgument='<%#Eval("ID") %>'/>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="td-i1">
                                                        <asp:ImageButton ID="imgDelete" runat="server" ImageAlign="AbsMiddle" ImageUrl="~/UserControls/img/deleten.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,ImgDel %>" CommandName="Del" CommandArgument='<%#Eval("ID") %>'/>
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="#" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="20px">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex + 1%>
                                    </ItemTemplate>
                                    <HeaderStyle Width="20px" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:BoundField DataField="CompanyGroupName" SortExpression="CompanyGroupName" HeaderText="<%$ Resources:Strings,Groups %>" />
                                <asp:BoundField DataField="DescEn" SortExpression="DescEn" HeaderText="<%$ Resources:Strings,EnglishName %>" />
                                <asp:BoundField DataField="DescAr" SortExpression="DescAr" HeaderText="<%$ Resources:Strings,ArabicName %>" />
                                <asp:TemplateField SortExpression="statusEn" HeaderText="<%$ Resources:Strings,Active %>">
                                    <ItemTemplate>
                                        <asp:Label ID="lblstatusAr" runat="server" Text='<%# Bind("statusEn") %>'></asp:Label>
                                        <asp:HiddenField ID="hfBuildingID" runat="server" Value='<%#Eval("ID") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                              <EmptyDataTemplate>
                                <div class="no-notification">
                                    <asp:Label ID="Label1" runat="server" Text="<%$ Resources:Strings,NoData %>"></asp:Label>
                                </div>
                            </EmptyDataTemplate>
                            <RowStyle CssClass="raw" />
                            <SelectedRowStyle BackColor="GrayText" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

