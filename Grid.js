$.namespace("Drwf.QRPresentationNextSteps");
/*
 * @class Drwf.QRPresentationNextSteps.Grid
 * @requires Drwf.model.QRPresentationNextSteps
 * @typedef {Object} Event
 * @typedef {Object} HTMLElement
 */
Drwf.QRPresentationNextSteps.Grid = {
	configuration: {
		autoBind: false,
		columns: [{
			field: "Description",
			headerAttributes: {
				title: "NEXT STEPS"
			},
			title: "NEXT STEPS"
		}, {
			field: "Opr",
			headerAttributes: {
				title: "OPR"
			},
			title: "OPR",
			editor: function (container, options) {
				var field = $('<input name="' + options.field + '" data-required-msg="OPR is required" required="required" />')
					.appendTo(container)
					.kendoComboBox({
						autoBind: false,
						dataTextField: "text",
						dataValueField: "value",
						dataSource: Drwf.ViewBag.OPRList,
						valuePrimitive: true
					})
					.data("kendoComboBox");
				field.input.css("background-color", "lightyellow");
			},
			width: 180
		}, {
			field: "Ecd",
			filterable: false,
			editor: function (container, options) {
				var input = $("<input/>");
				input.attr("name", options.field);
				input.appendTo(container);
				input.kendoDatePicker({});
			},
			format: "{0:MM/dd/yyyy}",
			headerAttributes: {
				title: "ECD"
			},
			title: "ECD",
			width: 110
		}, {
			field: "Actual",
			filterable: false,
			format: "{0:MM/dd/yyyy}",
			editor: function (container, options) {
				var input = $("<input/>");
				input.attr("name", options.field);
				input.appendTo(container);
				input.kendoDatePicker({});
			},
			headerAttributes: {
				title: "Actual"
			},
			title: "Actual",
			width: 110
			}, {
			field: "HelpNeeded",
				headerAttributes: {
					title: "HELP NEEDED"
				},
				title: "HELP NEEDED"
			}, {
			attributes: {
				style: "white-space: nowrap;"
			},
			command: [{
				click: function (e) {
					e.preventDefault();
					var grid = $(e.target).closest(".k-grid").data("kendoGrid");
					var data = grid.dataItem($(e.target).closest("tr"));
					data.State = "Archive";
					data.dirty = true;
					grid.saveChanges();
				},
				name: "archive",
				text: "Strike",
				visible: function (dataItem) {
					return !Drwf.ViewBag.ChartLocked && Drwf.ViewBag.IsInRole && dataItem.State === "Active";
				}
			}, {
				className: "bg-success",
				click: function (e) {
					e.preventDefault();
					var grid = $(e.target).closest(".k-grid").data("kendoGrid");
					var data = grid.dataItem($(e.target).closest("tr"));
					data.State = "Active";
					data.dirty = true;
					grid.saveChanges();
				},
				name: "activate",
				text: "Un-Strike",
				visible: function (dataItem) {
					return !Drwf.ViewBag.ChartLocked && Drwf.ViewBag.IsInRole && dataItem.State === "Archive";
				}
			}, {
				name: "edit",
				text: "Edit"
			}, {
				name: "destroy",
				text: "Delete"
			}],
			headerAttributes: {
				style: "text-align:center;",
				title: "Actions"
			},
			sortable: false,
			title: "ACTIONS",
			width: 150
		}],
		dataBound: function (e) {
			for (const row of e.sender.tbody.children()) {
				var item = $(row);
				if (e.sender.dataItem(item).get("State") === "Archive") {
					item.addClass("strike");
				} else {
					item.removeClass("strike");
				}
			}
			if (typeof Insite !== "undefined") {
				Insite.Presence.refresh();
				Insite.Hovercard.refresh();
			}
			$("[data-toggle='tooltip']").tooltip();
		},
		dataSource: {
			error: function (e) {
				Drwf.common.alertException(e);
				this.cancelChanges();
			},
			requestEnd: function (e) {
				if (e.type === "update") {
					this.read();
				}
			},
			schema: {
				data: "Data",
				errors: "Errors",
				model: Drwf.model.QRPresentationNextSteps,
				total: "Total"
			},
			transport: {
				create: {
					cache: false,
					complete: function (xhr) {
						Drwf.common.ajaxPostComplete(xhr.responseJSON);
					},
					data: {
						__RequestVerificationToken: $("input[name=__RequestVerificationToken]").val()
					},
					url: Drwf.baseUrl + "QRPresentationNextSteps/Create"
				},
				destroy: {
					cache: false,
					complete: function (xhr) {
						Drwf.common.ajaxPostComplete(xhr.responseJSON);
					},
					data: {
						__RequestVerificationToken: $("input[name=__RequestVerificationToken]").val()
					},
					url: Drwf.baseUrl + "QRPresentationNextSteps/Destroy"
				},
				read: {
					cache: false,
					complete: function (xhr) {
						Drwf.common.ajaxPostComplete(xhr.responseJSON);
					},
					type: "GET",
					url: Drwf.baseUrl + "QRPresentationNextSteps/Read"
				},
				update: {
					cache: false,
					complete: function (xhr) {
						Drwf.common.ajaxPostComplete(xhr.responseJSON);
					},
					data: {
						__RequestVerificationToken: $("input[name=__RequestVerificationToken]").val()
					},
					url: Drwf.baseUrl + "QRPresentationNextSteps/Update"
				},
				parameterMap: function (options, operation) {
					if (operation !== "read" && options.models) {
						return {
							models: kendo.stringify(options.models)
						};
					}
					return options.models;
				}
			},
			type: (function () {
				if (kendo.data.transports["aspnetmvc-ajax"]) {
					return "aspnetmvc-ajax";
				} else {
					throw new Error("The kendo.aspnetmvc.min.js script is not included.");
				}
			})()
		},
		editable: {
			confirmation: "Are you sure you want to delete this record?",
			createAt: "bottom",
			destroy: true,
			mode: "inline",
			update: true
		},
		messages: {
			noRecords: "No next steps"
		},
		navigatable: true,
		noRecords: true,
		pageable: {
			info: false,
			numeric: false,
			previousNext: false,
			refresh: true
		},
		scrollable: false,
		sortable: true,
		toolbar: [{
			name: "create",
			text: "New..."
		}]
	},
	/*
	 * This method is used to initialize data, set up configurations, and render document elements.
	 * @protected initDocument
	 */
	initDocument: function () {
		try {
			var me = this;
			const grid = me.data("kendoGrid");
			if (grid) {
				if (grid.options.editable === false) {
					me.find(".k-grid-toolbar").hide();
					grid.hideColumn(5);
					me.find(".k-grid-pager").hide();
				}
			}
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
		try {
			var me = this;
		} catch (exception) {
			console.error(kendo.format("Error: {0} on line {1} in {2}", exception.message, exception.lineNumber, exception.fileName));
		}
	}
};