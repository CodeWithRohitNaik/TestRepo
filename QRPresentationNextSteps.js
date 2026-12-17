$.namespace("Drwf.model");
Drwf.model.QRPresentationNextSteps = {
	id: "Id",
	fields: {
		Actual: {
			nullable: true,
			type: "date"
		},
		DefRepId: {
			editable: false,
			nullable: true,
			type: "number"
		},
		Description: {
			type: "string",
			validation: {
				required: true
			}
		},
		Ecd: {
			nullable: true,
			type: "date"
		},
		Id: {
			editable: false,
			type: "number"
		},
		Opr: {
			type: "string",
		},
		State: {
			defaultValue: "Active",
			editable: false,
			type: "string"
		},
		StatedByBemsId: {
			defaultValue: Drwf.User.BemsId,
			editable: false,
			type: "string"
		},
		StatedDate: {
			defaultValue: new Date(),
			editable: false,
			type: "date"
		},
		InsertedByBemsId: {
			defaultValue: Drwf.User.BemsId,
			editable: false,
			type: "string"
		},
		InsertedDate: {
			defaultValue: new Date(),
			editable: false,
			type: "date"
		},
		UpdatedByBemsId: {
			defaultValue: Drwf.User.BemsId,
			editable: false,
			type: "string"
		},
		UpdatedDate: {
			defaultValue: new Date(),
			editable: false,
			type: "date"
		},
		UserUpdatedBy: {
			defaultValue: {
				BemsId: Drwf.User.BemsId,
				DisplayName: Drwf.User.DisplayName
			},
			editable: false,
			type: "object"
		}
	}
};