$.namespace("Drwf.QrPresentation.Edit");
/*
 * @typedef {Object} Event
 */
$.extend(true, Drwf.QrPresentation.Edit, {
	gridUpload: Drwf.QrPresentation.UploadGrid,
	/*
	 * This method is used to initialize data, set up configurations, and render document elements.
	 * @protected initDocument
	 */
	update: function (onSaved) {
		var me = this;
		if (me.isDirty) {
			if (!me.validateRequiredFields()) {
				return;
			}
			if ($(me.form[0]["StatusQuo"]).val() == 'true' && $(me.form[0]["StatusQuoDate"]).val() == '') {
				alert('Please select status Quo Date');
				return;
			}
			$.ajax({
				data: me.form.serialize(),
				success: function (responseJSON) {
					if (responseJSON.Success) {
						me.isDirty = false;
						$('#Title').val(responseJSON.Data.Title);
						$('#Problem').val(responseJSON.Data.Problem);
					}
					Drwf.common.ajaxPostComplete(responseJSON);
					if (responseJSON.Success && typeof onSaved === "function") {
						onSaved();
					}
				},
				type: "POST",
				url: Drwf.baseUrl + "QrPresentation/Update"
			});
		}
	},
	validateRequiredFields: function () {
		var me = this;
		var missingFields = [];
		if (!$.trim(me.NewDR.value() || "")) {
			missingFields.push("New DR");
		}
		if (!$.trim(me.Recommendation.value() || "")) {
			missingFields.push("Recommendation");
		}
		if (!$.trim(me.SpoCogConcurrenceObtained.value() || "")) {
			missingFields.push("SPO Cog Concurrence Obtained?");
		}
		if (missingFields.length) {
			alert(missingFields.join(" and ") + " " + (missingFields.length === 1 ? "is" : "are") + " required.");
			return false;
		}
		return true;
	},
	initDocument: function () {
		try {
			var me = this;
			me.form = $("#FormQrPresentationModel");
			me.Model = Drwf.Models.QrPresentation;
			me.qrShowAllParts = $(".card-ShowAllParts");
			me.defRepParts = Drwf.Models.QrPresentation.DefRep.DefRepParts;
			me.BoeingCog = $("#BoeingCogBemsId")
				.kendoComboBox({
					autoWidth: true,
					dataSource: Drwf.ViewBag.BoeingCogList,
					dataTextField: "text",
					dataValueField: "value",
					filter: "contains",
					change: function (e) { Drwf.common.checkAndClearInvalidValue(e); },
					suggest: true,
					value: Drwf.Models.QrPresentation.BoeingCogBemsId
				}).data("kendoComboBox");
			me.C17DivisionEngineer = $("#C17DivisionEngineerBemsId")
				.kendoComboBox({
					autoWidth: true,
					dataSource: Drwf.ViewBag.C17DivisionEngineerList,
					dataTextField: "text",
					dataValueField: "value",
					filter: "contains",
					change: function (e) { Drwf.common.checkAndClearInvalidValue(e); },
					suggest: true,
					value: Drwf.Models.QrPresentation.C17DivisionEngineerBemsId
				}).data("kendoComboBox");
			me.C17DrFocal = $("#C17DrFocalBemsId")
				.kendoComboBox({
					autoWidth: true,
					dataSource: Drwf.ViewBag.C17DrFocalList,
					dataTextField: "text",
					dataValueField: "value",
					filter: "contains",
					change: function (e) { Drwf.common.checkAndClearInvalidValue(e); },
					suggest: true,
					value: Drwf.Models.QrPresentation.C17DrFocalBemsId
				}).data("kendoComboBox");
			me.qrShowAllParts = $(me.form[0]["QrShowAllParts"]).kendoSwitch({
				change: function (e) {
					e.sender.element.val(e.checked);
					me.Model.QrShowAllParts = e.checked;
					if (e.checked) {
						$(".card-ShowAllParts").show();
					} else {
						$(".card-ShowAllParts").hide();
					}
					me.toggleShowAllParts();
				},
				checked: me.Model.QrShowAllParts,
				messages: {
					checked: "Yes",
					unchecked: "No"
				},
			}).data("kendoSwitch");
			me.NewDR = $("#NewDR")
				.kendoComboBox({
					autoWidth: true,
					dataSource: Drwf.ViewBag.NewDrList,
					dataTextField: "text",
					dataValueField: "value",
					filter: "contains",
					change: function (e) { Drwf.common.checkAndClearInvalidValue(e); },
					suggest: true,
					value: Drwf.Models.QrPresentation.NewDR
				}).data("kendoComboBox");
			me.Recommendation = $("#Recommendation")
				.kendoComboBox({
					autoWidth: true,
					dataSource: Drwf.ViewBag.RecommendationList,
					dataTextField: "text",
					dataValueField: "value",
					filter: "contains",
					change: function (e) { Drwf.common.checkAndClearInvalidValue(e); },
					suggest: true,
					value: Drwf.Models.QrPresentation.Recommendation
				}).data("kendoComboBox");
			me.SpoCogConcurrenceObtained = $("#SpoCogConcurrenceObtained")
				.kendoComboBox({
					autoWidth: true,
					dataSource: Drwf.ViewBag.SpoCogConcurrenceObtainedList,
					dataTextField: "text",
					dataValueField: "value",
					filter: "contains",
					change: function (e) { Drwf.common.checkAndClearInvalidValue(e); },
					suggest: true,
					value: Drwf.Models.QrPresentation.SpoCogConcurrenceObtained
				}).data("kendoComboBox");
			me.statusQuo = $(me.form[0]["StatusQuo"]).kendoSwitch({
				change: function (e) {
					e.sender.element.val(e.checked);
					me.Model.StatusQuo = e.checked;
					Drwf.common.findSave(me.form).prop("disabled", false);
					me.isDirty = true;					
				},
				checked: me.Model.StatusQuo,
				messages: {
					checked: "Yes",
					unchecked: "No"
				}
			}).data("kendoSwitch");
			if (Drwf.Models.QrPresentation.DefRep.DefRepParts.length <= 1) {
				$("#QRShowAllPartsToggle").hide()
			}
			var configuration;
			if (Drwf.QRPresentationCompletedSinceLastReview.Grid.configuration) {
				configuration = $.extend({}, Drwf.QRPresentationCompletedSinceLastReview.Grid.configuration, {
					autoBind: true,
					dataBound: function (e) {
						if (Drwf.QRPresentationCompletedSinceLastReview.Grid.configuration.dataBound) {
							Drwf.QRPresentationCompletedSinceLastReview.Grid.configuration.dataBound.call(this, e);
						}
						me.tabIndent(e);
					},
					editable: Drwf.ViewBag.ChartLocked || !Drwf.ViewBag.IsInRole ? false : {
						confirmation: "Are you sure you want to delete this record?",
						createAt: "bottom",
						mode: "inline"
					},
					DefRepId: Drwf.ViewBag.DefRepId
				});
				configuration.dataSource.change = function (e) {
					if (e.action === "add") {
						e.items.forEach(function (item) {
							item.DefRepId = Drwf.ViewBag.DefRepId;
						});
					}
				};
				configuration.dataSource.transport.read.data = {
					DefRepId: Drwf.ViewBag.DefRepId,
				};
				me.QRPresentationCompletedSinceLastReview = $.extend(true, $(kendo.format("#grid-CompletedSinceLastReview-{0}", Drwf.ViewBag.DefRepId)).kendoGrid(configuration), Drwf.QRPresentationCompletedSinceLastReview.Grid);
				me.QRPresentationCompletedSinceLastReview.initDocument();
			}
			if (Drwf.QRPresentationCurrentStatus.Grid.configuration) {
				configuration = $.extend({}, Drwf.QRPresentationCurrentStatus.Grid.configuration, {
					dataBound: function (e) {
						if (Drwf.QRPresentationCurrentStatus.Grid.configuration.dataBound) {
							Drwf.QRPresentationCurrentStatus.Grid.configuration.dataBound.call(this, e);
						}
						me.tabIndent(e);
					},
					editable: Drwf.ViewBag.ChartLocked || !Drwf.ViewBag.IsInRole ? false : {
						confirmation: "Are you sure you want to delete this record?",
						createAt: "bottom",
						mode: "inline"
					},
					DefRepId: Drwf.ViewBag.DefRepId
				});
				configuration.dataSource.change = function (e) {
					if (e.action === "add") {
						e.items.forEach(function (item) {
							item.DefRepId = Drwf.ViewBag.DefRepId;
							item.Index = e.index;
						});
					}
				};
				configuration.dataSource.transport.read.data = {
					DefRepId: Drwf.ViewBag.DefRepId,
				};
				me.QRPresentationCurrentStatus = $.extend(true, $(kendo.format("#grid-CurrentStatus-{0}", Drwf.ViewBag.DefRepId)).kendoGrid(configuration), Drwf.QRPresentationCurrentStatus.Grid);
				me.QRPresentationCurrentStatus.initDocument();
			}
			if (Drwf.QRPresentationNextSteps.Grid.configuration) {
				configuration = $.extend({}, Drwf.QRPresentationNextSteps.Grid.configuration, {
					autoBind: true,
					dataBound: function (e) {
						if (Drwf.QRPresentationNextSteps.Grid.configuration.dataBound) {
							Drwf.QRPresentationNextSteps.Grid.configuration.dataBound.call(this, e);
						}
						me.tabIndent(e);
					},
					editable: Drwf.ViewBag.ChartLocked || !Drwf.ViewBag.IsInRole ? false : {
						confirmation: "Are you sure you want to delete this record?",
						createAt: "bottom",
						mode: "inline"
					},
					DefRepId: Drwf.ViewBag.DefRepId
				});
				configuration.dataSource.change = function (e) {
					if (e.action === "add") {
						e.items.forEach(function (item) {
							item.DefRepId = Drwf.ViewBag.DefRepId;
						});
					}
				};
				configuration.dataSource.transport.read.data = {
					DefRepId: Drwf.ViewBag.DefRepId,
				};
				me.QRPresentationNextSteps = $.extend(true, $(kendo.format("#grid-NextSteps-{0}", Drwf.ViewBag.DefRepId)).kendoGrid(configuration), Drwf.QRPresentationNextSteps.Grid);
				me.QRPresentationNextSteps.initDocument();
			}
			if (Drwf.QRPresentationCrcRcn.Grid.configuration) {
				configuration = $.extend({}, Drwf.QRPresentationCrcRcn.Grid.configuration, {
					autoBind: true,
					editable: Drwf.ViewBag.ChartLocked || !Drwf.ViewBag.IsInRole ? false : {
						confirmation: "Are you sure you want to delete this record?",
						createAt: "bottom",
						mode: "inline"
					},
					DefRepId: Drwf.ViewBag.DefRepId
				});
				configuration.dataSource.change = function (e) {
					if (e.action === "add") {
						e.items.forEach(function (item) {
							item.DefRepId = Drwf.ViewBag.DefRepId;
						});
					}
				};
				configuration.dataSource.transport.read.data = {
					DefRepId: Drwf.ViewBag.DefRepId
				};
				me.QRPresentationCrcRcn = $.extend(true, $(kendo.format("#grid-CrcRcn-{0}", Drwf.ViewBag.DefRepId)).kendoGrid(configuration), Drwf.QRPresentationCrcRcn.Grid);
				me.QRPresentationCrcRcn.initDocument();
			}
			me.defRepParts.forEach(function (defRepPart, index) {
				if (Drwf.QRPresentationRecommendedFix.Grid.configuration) {
					configuration = $.extend({}, Drwf.QRPresentationRecommendedFix.Grid.configuration, {
						autoBind: true,
						dataBound: function (e) {
							if (Drwf.QRPresentationRecommendedFix.Grid.configuration.dataBound) {
								Drwf.QRPresentationRecommendedFix.Grid.configuration.dataBound.call(this, e);
							}
							me.visibleStyling(e);
						},
						editable: Drwf.ViewBag.ChartLocked || !Drwf.ViewBag.IsInRole ? false : {
							confirmation: "Are you sure you want to delete this record?",
							createAt: "bottom",
							mode: "inline"
						},
						DefRepId: Drwf.ViewBag.DefRepId
					});
					configuration.dataSource.transport.read.data = {
						DefRepId: Drwf.ViewBag.DefRepId,
						PartId: Drwf.Models.QrPresentation.DefRep.DefRepParts[index].Part.Id
					};
					me.QRPresentationRecommendedFix = $.extend(true, $(kendo.format("#grid-RecommendedFix-{0}", defRepPart.Part.Id)).kendoGrid(configuration), Drwf.QRPresentationRecommendedFix.Grid);
					me.QRPresentationRecommendedFix.initDocument();
				}
				if (Drwf.QRPresentationRootCause.Grid.configuration) {
					configuration = $.extend({}, Drwf.QRPresentationRootCause.Grid.configuration, {
						autoBind: true,
						dataBound: function (e) {
							if (Drwf.QRPresentationRootCause.Grid.configuration.dataBound) {
								Drwf.QRPresentationRootCause.Grid.configuration.dataBound.call(this, e);
							}
							me.visibleStyling(e);
						},
						editable: Drwf.ViewBag.ChartLocked || !Drwf.ViewBag.IsInRole ? false : {
							confirmation: "Are you sure you want to delete this record?",
							createAt: "bottom",
							mode: "inline"
						},
						DefRepId: Drwf.ViewBag.DefRepId
					});
					configuration.dataSource.transport.read.data = {
						DefRepId: Drwf.ViewBag.DefRepId,
						PartId: Drwf.Models.QrPresentation.DefRep.DefRepParts[index].Part.Id
					};
					me.QRPresentationRootCause = $.extend(true, $(kendo.format("#grid-RootCauseFinding-{0}", defRepPart.Part.Id)).kendoGrid(configuration), Drwf.QRPresentationRootCause.Grid);
					me.QRPresentationRootCause.initDocument();
				}
			});
			if (Drwf.Models.QrPresentation.QrShowAllParts === true) {
				$(".card-ShowAllParts").show();
			} else if (Drwf.Models.QrPresentation.QrShowAllParts === false) {
				$(".card-ShowAllParts").hide();
			}
			me.gridUpload.initDocument();
			me.initEvents();
		} catch (exception) {
			console.error(kendo.format("Error: {0} on line {1} in {2}", exception.message, exception.lineNumber, exception.fileName));
		}
	},
	/*
	 * This method is used to initialize and attach event handler to DOM
	 * @protected initEvents
	 */
	initEvents: function () {
		var me = this;
		me.form.change(function () {
			me.isDirty = true;
			me.form.find("button[name='save']").prop("disabled", false);
		});
		if (Drwf.User.Roles.some(function (r) { return ["Administrator", "COG / QA", "DR Team", "MIP Project Manager"].indexOf(r.Name) != -1 })) {
			me.form.find("button[name='save']").on("click", function () {
				me.update();
			});
		} else {
			me.form.find("button[name='save']").remove();
		}
		me.form.find("button[name='createPresentation']").on("click", function () {
			if (!me.validateRequiredFields()) {
				return;
			}
			var presentationUrl = Drwf.baseUrl + "QRPresentationGenerator/Create/" + Drwf.ViewBag.DefRepId;
			if (me.isDirty) {
				me.update(function () {
					window.location.href = presentationUrl;
				});
			} else {
				window.location.href = presentationUrl;
			}
		});
		try {
			$("[data-toggle='tooltip']").tooltip();
		} catch (exception) {
			console.error(kendo.format("Error: {0} on line {1} in {2}", exception.message, exception.lineNumber, exception.fileName));
		}
	},
	tabIndent: function (e) {
		for (const row of e.sender.tbody.children()) {
			var item = $(row);
			//textChild of the row is the text column of the grid. We want to indent the text column not all <td> under the same <tr>.
			var textChild = item.children().not('.k-drag-cell').first();
			var dataItem = e.sender.dataItem(item);

			if (dataItem.get("Tab")) {
				textChild.addClass("indent");
			} else {
				textChild.removeClass("indent");
			}
		}
	},
	visibleStyling: function (e) {
		for (const row of e.sender.tbody.children()) {
			var item = $(row);
			//firstChild of the row is the first column of the grid. We want to indent the first column not all <td> under the same <tr>.
			var rowFirstChild = $(item[0].firstChild)
			var dataItem = e.sender.dataItem(item);
			if (dataItem.get("Visible") !== true) {
				rowFirstChild.addClass("strike");
			} else {
				rowFirstChild.removeClass("strike");
			}
		}
	},
	toggleShowAllParts: function () {
		$.post({
			cache: false,
			data: {
				__RequestVerificationToken: $("input[name=__RequestVerificationToken]").val(),
				defRepId: Drwf.Models.QrPresentation.DefRepId,
				qrShowAllParts: Drwf.Models.QrPresentation.QrShowAllParts
			},
			success: function (xhr) {
				Drwf.common.ajaxPostComplete(xhr.responseJSON);
			},
			url: Drwf.baseUrl + "QrPresentation/ToggleShowAllParts"
		});
	},
});
/**
 *  Specify a function to execute when the DOM is fully loaded.
 */
$(document).ready(function () {
	Drwf.QrPresentation.Edit.initDocument();
});