$.namespace("Drwf.QRPresentationCrcRcn");
Drwf.QRPresentationCrcRcn.Grid = {
	configuration: {
		autoBind: false,
		columns: [{
			field: "Text",
			headerAttributes: {
				title: "CRC/RCN"
			},
			title: "CRC/RCN"
		}, {
			attributes: {
				style: "white-space: nowrap;"
			},
			command: [{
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
			width: 110
		}],
		dataBound: function () {
			$("[data-toggle='tooltip']").tooltip();
		},
		dataSource: {
			error: function (e) {
				Drwf.common.alertException(e);
				this.cancelChanges();
			},
			requestEnd: function (e) {
				if (e.type === "create" || e.type === "update" || e.type === "destroy") {
					this.read();
				}
			},
			schema: {
				data: "Data",
				errors: "Errors",
				model: Drwf.model.QRPresentationGeneric,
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
					url: Drwf.baseUrl + "QRPresentationCrcRcn/Create"
				},
				destroy: {
					cache: false,
					complete: function (xhr) {
						Drwf.common.ajaxPostComplete(xhr.responseJSON);
					},
					data: {
						__RequestVerificationToken: $("input[name=__RequestVerificationToken]").val()
					},
					url: Drwf.baseUrl + "QRPresentationCrcRcn/Destroy"
				},
				read: {
					cache: false,
					complete: function (xhr) {
						Drwf.common.ajaxPostComplete(xhr.responseJSON);
					},
					type: "GET",
					url: Drwf.baseUrl + "QRPresentationCrcRcn/Read"
				},
				update: {
					cache: false,
					complete: function (xhr) {
						Drwf.common.ajaxPostComplete(xhr.responseJSON);
					},
					data: {
						__RequestVerificationToken: $("input[name=__RequestVerificationToken]").val()
					},
					url: Drwf.baseUrl + "QRPresentationCrcRcn/Update"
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
				}
				throw new Error("The kendo.aspnetmvc.min.js script is not included.");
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
			noRecords: "No CRC/RCN entries"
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
		sortable: false,
		toolbar: [{
			name: "create",
			text: "New..."
		}]
	},
	initDocument: function () {
		try {
			var grid = this.data("kendoGrid");
			if (grid && grid.options.editable === false) {
				this.find(".k-grid-toolbar").hide();
				grid.hideColumn(1);
				this.find(".k-grid-pager").hide();
			}
		} catch (exception) {
			console.error(kendo.format("Error: {0} on line {1} in {2}", exception.message, exception.lineNumber, exception.fileName));
		}
	}
};
