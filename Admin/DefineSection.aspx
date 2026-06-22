<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="DefineSection.aspx.vb" Inherits="Admin_DefineActivity" %>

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
                <div class="row">
                    <div class="col-lg-3">
                        <asp:Label ID="lblCompanyGroup" runat="server" CssClass="normaltxt" Text="<%$Resources:Strings, Groups %>"></asp:Label>
                        <asp:DropDownList ID="ddlGroup" runat="server" AppendDataBoundItems="true">
                        </asp:DropDownList>
                    </div>
                    <div class="col-lg-3">
                        <asp:Label ID="lblTextSearchArName" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, ArabicName %>"></asp:Label>
                        <asp:TextBox ID="txtSearchNameAr" runat="server" Width="209px" CssClass="txtboxar"
                            TabIndex="1"></asp:TextBox>
                    </div>
                    <div class="col-lg-3">
                        <asp:Label ID="lblTextSearchEnName" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, EnglishName %>"></asp:Label>
                        <asp:TextBox ID="txtSearchNameEn" runat="server" TabIndex="1" CssClass="txtbox"></asp:TextBox>
                    </div>

                   <div class="col-lg-2 mar-40">

                        <div class="text-center">
                            <asp:CheckBox ID="chkSearchActive" runat="server" Checked="True" Text=" " CssClass="Profiletitletxt"
                                TabIndex="1" meta:resourcekey="lblIsActiveResource1" />
                        </div>

                    </div>
                    <div class="col-lg-12">
                        <ul class="list-inline btn-list-block-sub">

                            <li>
                                <asp:Button ID="lnkAddNew" runat="server" SkinID="Add" Text="<%$ Resources:Strings,Add %>"></asp:Button>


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

                </div>
            </div>
            <!--
                <div class="row">
                      <div class="col-md-8">
                        <asp:Label ID="lblSearchResult" runat="server" Text="<%$ Resources:Strings,SearchCriteria %>" CssClass="newSearchCriteria"></asp:Label>
                    </div>
                      <div class="col-md-2 text-right">
                            <asp:Label ID="lblPageSize" runat="server" meta:resourcekey="lblPageSize" CssClass="newPageSize"></asp:Label>
                     </div>
                    <div class="col-md-2">
                          
                        <asp:DropDownList ID="ddlPageSize" runat="server" AutoPostBack="true" TabIndex="1" CssClass="dropDwnPaging" Width="40px">
                            <asp:ListItem Value="5" Text="05"></asp:ListItem>
                            <asp:ListItem Value="10" Text="10"></asp:ListItem>
                            <asp:ListItem Value="15" Text="15" Selected="True"></asp:ListItem>
                            <asp:ListItem Value="25" Text="25"></asp:ListItem>
                            <asp:ListItem Value="50" Text="50"></asp:ListItem>
                            <asp:ListItem Value="75" Text="75"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                  
                </div>
            -->






            <div class="table-responsive coloricon visit-table-block mar-minus-5">
                <asp:GridView ID="gvMofa" runat="server" AllowPaging="True" AllowSorting="True" SelectedRowStyle-BackColor="GrayText" AutoGenerateColumns="False"
                    CssClass="mGrid" RowStyle-CssClass="raw" Visible="False" PageSize="10" Width="100%" meta:resourcekey="gvUsersResource1">
                   
                    <PagerStyle CssClass="pgr" />
                    <AlternatingRowStyle CssClass="alt" />
                    <Columns>
                        <asp:TemplateField meta:resourcekey="TemplateFieldResource1" HeaderStyle-Width="20px">
                            <ItemTemplate>
                                <asp:CheckBox ID="chkMofa" Text=" " runat="server" meta:resourcekey="chkUserResource1" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="80px">
                            <ItemTemplate>
                                <table class="icons-tables-tr" cellpadding="1" cellspacing="1" border="0">
                                    <tr>
                                        <td>
                                            <div class="td-i1">
                                                <asp:ImageButton ID="imgViewData" runat="server" CausesValidation="False" TabIndex="1" ImageAlign="AbsMiddle" ImageUrl="~/UserControls/img/View.png" CssClass="Imagebtn"
                                                    ToolTip="<%$ Resources:Strings,imgView %>" OnClick="View_Click" onmouseover="this.src='../UserControls/img/View.png'" onmouseout="this.src='../UserControls/img/View.png'" />
                                            </div>
                                        </td>
                                        <td>
                                            <div class="td-i1">
                                                <asp:ImageButton ID="imgEdit" runat="server" CausesValidation="False" TabIndex="1" ImageAlign="AbsMiddle" ImageUrl="~/UserControls/img/edit.png" CssClass="Imagebtn"
                                                    ToolTip="<%$ Resources:Strings,imgEdit %>" OnClick="Update_Click" onmouseover="this.src='../UserControls/img/edit.png'" onmouseout="this.src='../UserControls/img/edit.png'" />
                                            </div>
                                        </td>
                                        <td>
                                            <div class="td-i1">
                                                <asp:ImageButton ID="imgDelete" runat="server" CausesValidation="False" TabIndex="1" ImageAlign="AbsMiddle" ImageUrl="~/UserControls/img/deleten.png" CssClass="Imagebtn"
                                                    ToolTip="<%$ Resources:Strings,ImgDel %>" OnClick="Delete_Click" onmouseover="this.src='../UserControls/img/deleten.png'" onmouseout="this.src='../UserControls/img/deleten.png'" />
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
                        </asp:TemplateField>
                        <asp:TemplateField ControlStyle-CssClass="tableAlign" SortExpression="CompanyGroupEn" HeaderText="<%$Resources:Strings, Groups %>">
                            <ItemTemplate>
                                <asp:Label ID="lblGroup" runat="server" Text='<%# Bind("CompanyGroupEn")%>'></asp:Label>
                            </ItemTemplate>
                            <ControlStyle CssClass="tableAlign" />
                            <ItemStyle />
                        </asp:TemplateField>
                        <asp:TemplateField ControlStyle-CssClass="tableAlign" SortExpression="DescEn" HeaderText="<%$Resources:Strings, EnglishName %>">
                            <ItemTemplate>
                                <asp:Label ID="lblENG_NAME" runat="server" Text='<%# Bind("DescEn") %>'></asp:Label>
                            </ItemTemplate>
                            <ControlStyle CssClass="tableAlign" />
                            <ItemStyle />
                        </asp:TemplateField>
                        <asp:TemplateField ControlStyle-CssClass="tableAlign" SortExpression="DescAr" HeaderText="<%$Resources:Strings, ArabicName %>">
                            <ItemTemplate>
                                <asp:Label ID="lblAR_NAME" runat="server" Text='<%# Bind("DescAr") %>'></asp:Label>
                            </ItemTemplate>
                            <ControlStyle CssClass="tableAlign" />
                            <ItemStyle />
                        </asp:TemplateField>
                        <asp:TemplateField SortExpression="statusEn" meta:resourcekey="GrdColumn8">
                            <ItemTemplate>

                                <asp:Label ID="lblstatusAr" runat="server" Text='<%# Bind("statusEn") %>'></asp:Label>

                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblID" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.ID") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

            <script type="text/javascript">
                function confirmDelete(gvName) {
                    var TargetBaseControl = null;
                    try {
                        //get target base control.
                        TargetBaseControl = document.getElementById(gvName);

                    }
                    catch (err) {
                        TargetBaseControl = null;
                    }

                    if (TargetBaseControl == null) {
                        alert('<%=GetGlobalResourceObject("Strings", "DeleteNone") %>');
                            return false;
                        }

                        //get all the control of the type INPUT in the base control.
                        var Inputs = TargetBaseControl.getElementsByTagName("input");
                        var TargetChildControl = "chkMofa";
                        for (var n = 0; n < Inputs.length; ++n) {
                            if (Inputs[n].type == 'checkbox' && Inputs[n].checked && Inputs[n].id.indexOf(TargetChildControl, 0) >= 0) {
                                return confirm('<%=GetGlobalResourceObject("Strings", "DeleteConfirm") %>');
                            }

                        }
                        alert('<%=GetGlobalResourceObject("Strings", "DeleteSelectOne") %>');
                    return false;
                }
            </script>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

