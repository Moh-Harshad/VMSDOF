<%@ Page Language="VB" AutoEventWireup="false" CodeFile="PendingVisitRequest.aspx.vb" Inherits="PendingVisitRequest"
    MasterPageFile="~/Default/DefaultMaster.master" Theme="SvTheme" %>

<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:HiddenField ID="hdStatus" runat="server" Value="-1" />
            <uc1:PageHeader ID="PageHeader1" runat="server" />
            <div class="Svpanel">
                <div class="row">
                    <div class="col-md-3">
                        <div class="mar-y10 clearfix">
                            <div class="pull-left">
                                <asp:Label ID="lblVisitorName" runat="server" Text="<%$Resources:Strings, VisitorName %>"></asp:Label>
                            </div>
                            <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
                            <%--                            <asp:DropDownList ID="ddlCompanyGroup" runat="server" AutoPostBack="True" AppendDataBoundItems="True">
                            </asp:DropDownList>--%>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="mar-y10 clearfix">
                            <div class="pull-left">
                                <asp:Label ID="lblEmail" runat="server" Text="<%$Resources:Strings, Email %>"></asp:Label>
                            </div>
                            <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3" style="padding-top: 35px;">

                        <asp:Button ID="btnSearch" runat="server" SkinID="Search" Text="<%$Resources:Strings, Search %>" CssClass="btn btn-primary" Style="margin-top: 0px;" />

                    </div>
                </div>
            </div>
            <div>
                <div>
                    <div class="table-responsive coloricon visit-table-block">
                        <asp:GridView ID="gvVisitors" runat="server" AutoGenerateColumns="False" CssClass="mGrid" Width="100%">
                            <Columns>
                                <asp:TemplateField HeaderText="#" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex + 1%>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:BoundField DataField="AppNo" SortExpression="AppNo" HeaderText="<%$Resources:Strings, RequestNo %>" />
                                <asp:BoundField DataField="VisitorName" SortExpression="VisitorName" HeaderText="<%$Resources:Strings, VisitorName %>" />
                                <asp:BoundField DataField="Email" SortExpression="Email" HeaderText="<%$Resources:Strings, Email %>" />
                                <asp:BoundField DataField="Mobile" SortExpression="Mobile" HeaderText="<%$Resources:Strings, MobileNo %>" />
                                <asp:BoundField DataField="DocumentNo" SortExpression="DocumentNo" HeaderText="<%$Resources:Strings, DocumentNo %>" />
                                <asp:BoundField DataField="Nationality" SortExpression="Nationality" HeaderText="<%$Resources:Strings, Nationality %>" />
                                <asp:BoundField DataField="CompanyName" SortExpression="CompanyName" HeaderText="<%$Resources:Strings, Company %>" />
                                <asp:BoundField DataField="StatusDesc" SortExpression="StatusDesc" HeaderText="<%$Resources:Strings, Status %>" />
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <table cellpadding="1" cellspacing="1" border="0">
                                            <tr>
                                                <td style="border-width: 0px;">
                                                    <asp:ImageButton ID="imgEdit" runat="server" CausesValidation="False" TabIndex="1" ImageAlign="AbsMiddle" ImageUrl="~/Images/Icons/approve.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,ApproveApp %>" CommandName="Approved" CommandArgument='<%# Eval("VisitorID") %>' />
                                                </td>
                                                <td style="border-width: 0px;">
                                                    <asp:ImageButton ID="imgDelete" runat="server" CausesValidation="False" TabIndex="1" ImageAlign="AbsMiddle" ImageUrl="~/Images/Icons/reject.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,RejectedApp %>" CommandName="Rejected" CommandArgument='<%# Eval("VisitorID") %>' />

                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="80px"></ItemStyle>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <asp:Repeater ID="rptPager" runat="server">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkPage" runat="server" CssClass="PagerStyler" Text='<%#Eval("Text") %>'
                                    CommandArgument='<%# Eval("Value") %>' Enabled='<%# Eval("Enabled") %>' CommandName="Paging"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </div>
            <script type="text/javascript">
                //                $(document).ready(function () {
                //                    setTimeout(function () { DataLoad() }, 10000);
                //                });

                setTimeout(function () { DataLoad() }, 10000);

                function DataLoad() {


                   <%-- var status = $("#<%=hdStatus.ClientID %>").val();
                    if (status == 0) {
                        $("#<%=lnkExpected.ClientID %>").trigger("click");;
                    }
                    else if (status == -1) {
                        $("#<%=lnkTotal.ClientID %>").trigger("click");;
                    }
                    else if (status == 1) {
                        $("#<%=lnkCheckIn.ClientID %>").trigger("click");;
                    }
                    else if (status == 2) {
                        $("#<%=lnkCheckOut.ClientID %>").trigger("click");;
                    }--%>
                }
            </script>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
