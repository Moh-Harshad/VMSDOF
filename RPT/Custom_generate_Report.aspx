<%@ Page Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false"
    CodeFile="Custom_generate_Report.aspx.vb" Inherits="Custom_generate_Report" %>

<%@ Register Src="~/UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

      <style type="text/css">
        /* your existing CSS stays here */

        /* Force integer pixel rendering on RadListBox */
        .RadListBox,
        .RadListBox .rlbGroup,
        .RadListBox .rlbList {
            height: 400px !important;
            width: 500px !important;
            box-sizing: content-box !important;
        }
    </style>

    <%-- ADD THIS SCRIPT BELOW YOUR CSS --%>
    <script type="text/javascript">
        function pageLoad() {
            // Fix Telerik RadListBox float pixel postback issue
            // Force integer pixel values on all RadListBox controls
            var listBoxes = document.querySelectorAll('.RadListBox');
            for (var i = 0; i < listBoxes.length; i++) {
                // Force integer height and width
                listBoxes[i].style.height = '400px';
                listBoxes[i].style.width = '500px';

                // Fix inner list elements
                var lists = listBoxes[i].querySelectorAll('.rlbList');
                for (var j = 0; j < lists.length; j++) {
                    lists[j].style.height = '400px';
                    lists[j].style.width = '500px';
                }
            }
        }
    </script>


    <style type="text/css">
        .chartclass{
    height: 46px;
    width: 80px;
}
         .RadListBox_Default .rlbButtonAreaLeft .rlbTransferToDisabled .rlbButtonText, .RadListBox_Default .rlbButtonAreaRight .rlbTransferFromDisabled .rlbButtonText, .RadListBox_Default .rlbButtonAreaLeft .rlbTransferToDisabled:hover .rlbButtonText, .RadListBox_Default .rlbButtonAreaRight .rlbTransferFromDisabled:hover .rlbButtonText {
     height: 15px;
}
 .RadListBox_Default .rlbButtonAreaRight .rlbTransferToDisabled .rlbButtonText, .RadListBox_Default .rlbButtonAreaLeft .rlbTransferFromDisabled .rlbButtonText, .RadListBox_Default .rlbButtonAreaLeft .rlbTransferFromDisabled:hover .rlbButtonText, .RadListBox_Default .rlbButtonAreaRight .rlbTransferToDisabled:hover .rlbButtonText {
     height: 15px;
}
 .RadListBox_Default .rlbButtonAreaLeft .rlbTransferAllTo .rlbButtonText, .RadListBox_Default .rlbButtonAreaRight .rlbTransferAllFrom .rlbButtonText {
     height: 15px;
}
 .RadListBox_Default .rlbButtonAreaRight .rlbTransferAllToDisabled .rlbButtonText, .RadListBox_Default .rlbButtonAreaLeft .rlbTransferAllFromDisabled .rlbButtonText, .RadListBox_Default .rlbButtonAreaLeft .rlbTransferAllFromDisabled:hover .rlbButtonText, .RadListBox_Default .rlbButtonAreaRight .rlbTransferAllToDisabled:hover .rlbButtonText {
     height: 15px;
}
 .RadListBox_Default .rlbMoveUpDisabled .rlbButtonText, .RadListBox_Default .rlbMoveUpDisabled:hover .rlbButtonText {
     height: 15px;
}
 .RadListBox_Default .rlbMoveDownDisabled .rlbButtonText, .RadListBox_Default .rlbMoveDownDisabled:hover .rlbButtonText {
     height: 15px;
}
 .RadListBox_Default .rlbButtonAreaLeft .rlbTransferTo .rlbButtonText, .RadListBox_Default .rlbButtonAreaRight .rlbTransferFrom .rlbButtonText {
     height: 15px;
}
 .RadListBox_Default .rlbButtonAreaRight .rlbTransferTo .rlbButtonText, .RadListBox_Default .rlbButtonAreaLeft .rlbTransferFrom .rlbButtonText {
     height: 15px;
}
 .RadListBox_Default .rlbButtonAreaLeft .rlbTransferAllToDisabled .rlbButtonText, .RadListBox_Default .rlbButtonAreaRight .rlbTransferAllFromDisabled .rlbButtonText, .RadListBox_Default .rlbButtonAreaLeft .rlbTransferAllToDisabled:hover .rlbButtonText, .RadListBox_Default .rlbButtonAreaRight .rlbTransferAllFromDisabled:hover .rlbButtonText {
     height: 15px;
}
 .RadListBox_Default .rlbButtonAreaRight .rlbTransferAllTo .rlbButtonText, .RadListBox_Default .rlbButtonAreaLeft .rlbTransferAllFrom .rlbButtonText {
     height: 15px;
}
        .WizardClass td, .WizardClass th
        {
            text-align:left !Important;
            height: 50px;
            vertical-align:top!Important; 
        }
        .WizardClass  input[type="submit"] {
            margin-top: 15px;
        }
        .gridview  td, .gridview th
        { 
            height: auto!Important; 
            vertical-align:middle!Important; 
        }
        .ui-radio td, .ui-radio th
        { 
            height: auto!Important; 
            vertical-align:middle!Important; 
        }
        .empty-label
        {
            height: 31px !Important;
        }
        .rcInputCell
        {
            vertical-align:top; 
        }
        .rlbButtonText
        {
            min-height:15px;
        }
        .RadListBox .rlbButton
        {
            line-height:0px !important;
            margin:4px 6px !important;
        }
        .RadListBox_Default .rlbButtonAreaLeft .rlbTransferTo .rlbButtonText, .RadListBox_Default .rlbButtonAreaRight .rlbTransferFrom .rlbButtonText
        {
            background-position: 0px -76px!important;
        }
        .RadListBox_Default .rlbButtonAreaLeft .rlbTransferToDisabled .rlbButtonText, .RadListBox_Default .rlbButtonAreaRight .rlbTransferFromDisabled .rlbButtonText, .RadListBox_Default .rlbButtonAreaLeft .rlbTransferToDisabled:hover .rlbButtonText, .RadListBox_Default .rlbButtonAreaRight .rlbTransferFromDisabled:hover .rlbButtonText
        {
            background-position: -200px -77px !important;
        }
        .RadListBox_Default .rlbButtonAreaRight .rlbTransferToDisabled .rlbButtonText, .RadListBox_Default .rlbButtonAreaLeft .rlbTransferFromDisabled .rlbButtonText, .RadListBox_Default .rlbButtonAreaLeft .rlbTransferFromDisabled:hover .rlbButtonText, .RadListBox_Default .rlbButtonAreaRight .rlbTransferToDisabled:hover .rlbButtonText
        {
            background-position: -200px -101px !important;
        }
        .RadListBox_Default .rlbButtonAreaRight .rlbTransferAllToDisabled .rlbButtonText, .RadListBox_Default .rlbButtonAreaLeft .rlbTransferAllFromDisabled .rlbButtonText, .RadListBox_Default .rlbButtonAreaLeft .rlbTransferAllFromDisabled:hover .rlbButtonText, .RadListBox_Default .rlbButtonAreaRight .rlbTransferAllToDisabled:hover .rlbButtonText
        {
            background-position: -200px -152px !important;
        }
        .RadListBox_Default .rlbButtonAreaLeft .rlbTransferAllTo .rlbButtonText, .RadListBox_Default .rlbButtonAreaRight .rlbTransferAllFrom .rlbButtonText
        {
            background-position: 0 -127px !important;
        }
        .RadListBox_Default .rlbMoveUpDisabled .rlbButtonText, .RadListBox_Default .rlbMoveUpDisabled:hover .rlbButtonText
        {
            background-position: -200px -2px !important;
        }
        .RadListBox_Default .rlbMoveDownDisabled .rlbButtonText, .RadListBox_Default .rlbMoveDownDisabled:hover .rlbButtonText
        {
            background-position: -200px -27px !important;
        }

      
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:PageHeader ID="PageHeader1" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="Svpanel">
                <div class="row">
                    <div class="col-md-12">
                        <div class="CustomtblHeader">
                            <asp:Label ID="lbstepHeader" SkinID="bold" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>
            
                <div class="row">
                    <div class="col-md-12 WizardClass">
                        <asp:Wizard ID="wrdQuery" runat="server" Width="100%" ActiveStepIndex="0"
                            EnableTheming="True" DisplaySideBar="False">

                            <WizardSteps>
                                <asp:WizardStep ID="WizardStep1" runat="server" Title  ="<%$ Resources:Strings,lblSELECTFIELDSTODISPLAY %>"
                                    StepType="Start" meta:resourcekey="WizardStep1Resource1">
                                    <div class="row">
                                        <div class="col-md-4">
                                            <asp:Label ID="lblViewName" runat="server"   Text ="<%$ Resources:Strings,lblSelectDataSource %>" ></asp:Label>
                                            <asp:DropDownList ID="ddlNames" runat="server" AppendDataBoundItems="true"></asp:DropDownList>
                                        </div>
                                    </div>
                                </asp:WizardStep>

                                <asp:WizardStep ID="WizardStep2" runat="server"  Title ="<%$ Resources:Strings,lblBuildConditions %>" AllowReturn="false">
                                   <div class="row">
                                        <%-- LEFT SIDE - Available Fields --%>
                                        <div class="col-sm-5">
                                            <asp:Label ID="lblFields" runat="server" 
                                                Text="<%$ Resources:Strings,lblAvilableFields %>">
                                            </asp:Label>
                                            <Telerik:RadListBox ID="lstTables" runat="server" 
                                                AllowTransfer="False"
                                                SelectionMode="Multiple"
                                                Width="500px"
                                                Height="400px">
                                              
                                            </Telerik:RadListBox>
                                        </div>

                                        <%-- MIDDLE - Manual Transfer Buttons --%>
                                        <div class="col-sm-2" style="text-align:center; padding-top:160px;">
                                            <asp:Button ID="btnMoveAll" runat="server" 
                                                Text="&gt;&gt;" 
                                                OnClick="btnMoveAll_Click" 
                                                CssClass="btn btn-default btn-sm"
                                                style="display:block; width:55px; margin:4px auto;" />
                                            <asp:Button ID="btnMove" runat="server" 
                                                Text="&gt;" 
                                                OnClick="btnMove_Click" 
                                                CssClass="btn btn-default btn-sm"
                                                style="display:block; width:55px; margin:4px auto;" />
                                            <asp:Button ID="btnRemove" runat="server" 
                                                Text="&lt;" 
                                                OnClick="btnRemove_Click" 
                                                CssClass="btn btn-default btn-sm"
                                                style="display:block; width:55px; margin:4px auto;" />
                                            <asp:Button ID="btnRemoveAll" runat="server" 
                                                Text="&lt;&lt;" 
                                                OnClick="btnRemoveAll_Click" 
                                                CssClass="btn btn-default btn-sm"
                                                style="display:block; width:55px; margin:4px auto;" />
                                        </div>

                                        <%-- RIGHT SIDE - Selected Fields --%>
                                        <div class="col-sm-5">
                                            <asp:Label ID="lblFields1" runat="server" 
                                                Text="<%$ Resources:Strings,lblSelectedFields %>">
                                            </asp:Label>
                                            <Telerik:RadListBox ID="lstSelectedTables" runat="server" 
                                                AllowReorder="False"
                                                Width="500px"
                                                Height="400px">
                                            
                                            </Telerik:RadListBox>
                                        </div>
                                    </div>
                                </asp:WizardStep>

                          

                                <asp:WizardStep ID="WizardStep3" runat="server"  Title ="<%$ Resources:Strings,lblSelectFieldsToSort %>" AllowReturn="false">
                                    <div class="row">
                                        <div class="col-md-4">
                                            <asp:Label ID="Label6" runat="server"   Text ="<%$ Resources:Strings,lblSelectField %>"></asp:Label>
                                            <asp:DropDownList ID="ddlwhere" runat="server" Width="120px" AppendDataBoundItems="true"
                                                AutoPostBack="true">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-2">
                                            <asp:Label ID="Label7" runat="server" Text ="<%$ Resources:Strings,lblSelectOperator %>"></asp:Label>
                                            <asp:DropDownList ID="ddlOperator" runat="server" Width="75px">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-3">
                                            <asp:Label ID="lblCondition" runat="server"  Text ="<%$ Resources:Strings,lblEnterValue %>"></asp:Label>
                                            <asp:TextBox ID="txtCondition" runat="server"></asp:TextBox>
                                            <Telerik:RadDatePicker ID="rdbCondition" runat="server" MinDate="1900-01-01" Culture="en-GB"
                                                HiddenInputTitleAttibute="Visually hidden input created for functionality purposes."
                                                WrapperTableSummary="Table holding date picker control for selection of dates."
                                                Width="150px" Visible="false">
                                                <Calendar ID="Calendar1" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False"
                                                    ViewSelectorText="x" runat="server">
                                                </Calendar>
                                                <DatePopupButton ImageUrl="" HoverImageUrl="" CssClass=""></DatePopupButton>
                                                <DateInput ID="DateInput1" DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy"
                                                    LabelCssClass="" LabelWidth="64px" runat="server">
                                                </DateInput>
                                            </Telerik:RadDatePicker>
                                        </div>
                                        <div class="col-md-2 mar-5">
                                            <asp:Label ID="Label2" runat="server" Text=" " SkinID="empty-label"></asp:Label>
                                            <asp:DropDownList ID="ddlLogicalOp" runat="server" Width="50px">
                                                <asp:ListItem Selected="True">----</asp:ListItem>
                                                <asp:ListItem>AND</asp:ListItem>
                                                <asp:ListItem>OR</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-1">
                                            <asp:Label ID="Label3" runat="server" Text=" " SkinID="empty-label"></asp:Label>
                                            <asp:ImageButton ID="imbAdd" runat="server" ImageUrl="~/Images/AddRecord.gif" ToolTip="Add Conditions"
                                                style="padding: 10px 0px;" />
                                        </div>
                                    </div>
                                    <div class="clear space-sm">
                                    </div>
                                    <div class="">
                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="table-responsive  coloricon visit-table-block">
                                                    <asp:GridView ID="gvConditions" runat="server" Width="60%" AutoGenerateColumns="False">

                                                        <Columns>
                                                            <asp:CommandField ButtonType="Image" DeleteImageUrl="../UserControls/img/deleten.png" ShowDeleteButton="True" HeaderText="Delete" />
                                                          
                                                            <asp:BoundField DataField="Field" HeaderText="Field" />
                                                         
                                                          
                                                                <asp:BoundField DataField="Operation" HeaderText="Operator" />
                                                        
                                                         
                                                            <asp:BoundField DataField="Value" HeaderText="Value" />
                                                            
                                                          
                                                            <asp:BoundField DataField="Logical" HeaderText="Logical Operator" />
                                                           
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </asp:WizardStep>

                                <asp:WizardStep ID="WizardStep4" runat="server" Title="Export report to PDF/EXCEl/word"
                                    AllowReturn="false">
                                    <div class="row">
                                        <div class="col-md-4">
                                            <asp:Label ID="lblSort" runat="server" Text="Select Field To Sort"></asp:Label>
                                            <asp:DropDownList ID="ddlSort" runat="server" Width="200px" AppendDataBoundItems="true">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:Label ID="Label8" runat="server" Text="Order By"></asp:Label>
                                            <asp:RadioButtonList ID="rdoOrder" runat="server" RepeatDirection="Horizontal">
                                                <asp:ListItem Value="ASC" Text="Asc" Selected="True"></asp:ListItem>
                                                <asp:ListItem Value="DESC" Text="Dsc"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>
                                    </div>
                                </asp:WizardStep>

                                <asp:WizardStep ID="WizardStep5" runat="server" Title="Export report to PDF/EXCEl/word"
                                    AllowReturn="false">
                                    <div id="Table2">
                                        <div class="row">
                                            <div class="col-md-6">
                                                <asp:TextBox ID="txtWhere" Visible="false" runat="server" TabIndex="2" TextMode="MultiLine"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="clear space-sm">
                                        </div>
                                        <div class="row">
                                            <div class="col-md-12">
                                            
                                                <asp:ImageButton ID="imgExcel" runat="server"  ImageAlign="AbsMiddle"
                                                    ImageUrl="~/Images/exportExcel.png" TabIndex="1"
                                                    ToolTip="Export To Excel"
                                                    OnClick="Excel_Click" CssClass="btn btn-default btn-sml mar-0"  />
                                            
                                           
                                            </div>
                                        </div>
                                        <div class="row" id="Chart" runat="server" visible="false">
                                            <div class="col-md-12">
                                                <div class="row">
                                                    <div class="col-md-6">
                                                        <asp:Label ID="lblcharttype" runat="server" ></asp:Label>
                                                        <asp:DropDownList ID="ddlcharttype" runat="server" AutoPostBack="true" >
                                                            <asp:ListItem Value="1" Text="Column Chart" ></asp:ListItem>
                                                            <asp:ListItem Value="2" Text="Pie Chart" ></asp:ListItem>
                                                            <asp:ListItem Value="3" Text="Bar Chart"></asp:ListItem>
                                                            <asp:ListItem Value="4" Text="Boxplot Chart" ></asp:ListItem>
                                                            <asp:ListItem Value="5" Text="Funnel Chart" ></asp:ListItem>
                                                            <asp:ListItem Value="6" Text="Point chart" ></asp:ListItem>
                                                            <asp:ListItem Value="7" Text="Spilinr Chart" ></asp:ListItem>
                                                            <asp:ListItem Value="8" Text="Bubble Chart" ></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>
                                                <asp:Chart ID="chvisit" runat="server" BackColor="Silver" Width="650px" Height="500px"
                                                    BorderColor="196, 162, 95" BorderDashStyle="Solid" BackSecondaryColor="White"
                                                    BackGradientStyle="TopBottom" BorderWidth="2" ImageLocation="~/TempImages/" ImageStorageMode="UseImageLocation"
                                                    >
                                                    <Titles>
                                                        <asp:Title ShadowColor="196, 162, 95" Font="Verdana, 14.25pt, style=Bold" ShadowOffset="3"
                                                            Text="" ForeColor="26, 59, 105">
                                                        </asp:Title>
                                                    </Titles>
                                                    <Legends>
                                                        <asp:Legend Enabled="False" IsTextAutoFit="False" Name="Default" BackColor="Transparent"
                                                            Font="Trebuchet MS, 8.25pt, style=Bold">
                                                        </asp:Legend>
                                                    </Legends>
                                                    <BorderSkin SkinStyle="None" BackColor="196, 162, 95"></BorderSkin>
                                                    <Series>
                                                        <asp:Series IsValueShownAsLabel="True" ChartArea="ChartArea1" Name="Default" BorderColor="180, 26, 59, 105"
                                                            IsXValueIndexed="True" CustomProperties="DrawingStyle=Cylinder, LabelStyle=BottomLeft"
                                                            Font="Courier New, 9pt">
                                                        </asp:Series>
                                                    </Series>
                                                    <ChartAreas>
                                                        <asp:ChartArea Name="ChartArea1" BorderColor="64, 64, 64, 64" BorderDashStyle="Solid"
                                                            BackSecondaryColor="White" BackColor="64, 165, 191, 228" ShadowColor="Transparent"
                                                            BackGradientStyle="TopBottom">
                                                            <AxisY2 Enabled="false">
                                                            </AxisY2>
                                                            <AxisX2 Enabled="false">
                                                            </AxisX2>
                                                            <Area3DStyle Rotation="10" Perspective="10" Inclination="15" IsRightAngleAxes="False"
                                                                WallWidth="0" IsClustered="False" />
                                                            <AxisY LineColor="64, 64, 64, 64" IsLabelAutoFit="False" ArrowStyle="Triangle">
                                                                <LabelStyle Font="Trebuchet MS, 8pt, style=Bold" />
                                                                <MajorGrid LineColor="64, 64, 64, 64" />
                                                            </AxisY>
                                                            <AxisX LineColor="64, 64, 64, 64" ArrowStyle="Triangle" IsMarksNextToAxis="False"
                                                                LineWidth="0" TitleFont="Verdana, 8.25pt" IsLabelAutoFit="False" LabelAutoFitMaxFontSize="13">
                                                                <LabelStyle Font="Times New Roman, 8.25pt" />
                                                                <MajorGrid LineColor="64, 64, 64, 64" />
                                                            </AxisX>
                                                        </asp:ChartArea>
                                                    </ChartAreas>
                                                </asp:Chart>
                                            </div>
                                        </div>
                                    </div>
                                </asp:WizardStep>

                            </WizardSteps>
                        </asp:Wizard>

                    </div>

                </div>
           </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

