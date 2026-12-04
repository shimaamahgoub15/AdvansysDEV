namespace Terrasoft.Core.Process
{

	using System;
	using System.Collections.Generic;
	using System.Collections.ObjectModel;
	using System.Drawing;
	using System.Globalization;
	using System.Text;
	using Terrasoft.Common;
	using Terrasoft.Core;
	using Terrasoft.Core.Configuration;
	using Terrasoft.Core.DB;
	using Terrasoft.Core.Entities;
	using Terrasoft.Core.Process;
	using Terrasoft.Core.Process.Configuration;

	#region Class: UsrCalcAverageTicketPriceProcessMethodsWrapper

	/// <exclude/>
	public class UsrCalcAverageTicketPriceProcessMethodsWrapper : ProcessModel
	{

		public UsrCalcAverageTicketPriceProcessMethodsWrapper(Process process)
			: base(process) {
			AddScriptTaskMethod("ScriptTask1Execute", ScriptTask1Execute);
		}

		#region Methods: Private

		private bool ScriptTask1Execute(ProcessExecutingContext context) {
			var esq = new EntitySchemaQuery(
			    UserConnection.EntitySchemaManager,
			    "UsrYacht"
			);
			
			// Add columns
			var passengersCountColumn = esq.AddColumn("UsrPassengerCount");
			var priceColumn = esq.AddColumn("UsrPrice");
			
			// Get Drive Type parameter
			Guid driveTypeId = Get<Guid>("DriveTypeIdParameter");
			
			// Filter by Drive Type
			var typeFilter = esq.CreateFilterWithParameters(
			    FilterComparisonType.Equal,
			    "UsrDriveType",
			    driveTypeId
			);
			
			esq.Filters.Add(typeFilter);
			
			// Get yachts
			var entityCollection = esq.GetEntityCollection(UserConnection);
			
			// Calculate average ticket price
			decimal sumTicketPrices = 0;
			int validCount = 0;
			
			foreach (var entity in entityCollection)
			{
			    int passengersCount =
			        entity.GetTypedColumnValue<int>(
			            passengersCountColumn.Name
			        );
			
			    decimal price =
			        entity.GetTypedColumnValue<decimal>(
			            priceColumn.Name
			        );
			
			    if (passengersCount > 0)
			    {
			        decimal ticketPrice = price / passengersCount;
			
			        sumTicketPrices += ticketPrice;
			        validCount++;
			    }
			}
			
			// Calculate result
			decimal result = 0;
			
			if (validCount > 0)
			{
			    result = sumTicketPrices / validCount;
			}
			
			// Prepare SQL Text
			string sqlText = @"
			SELECT
			    AVG(CAST(UsrPrice AS DECIMAL(18,2)) /
			    NULLIF(UsrPassengerCount, 0)) AS AvgTicketPrice
			FROM UsrYacht
			WHERE UsrDriveTypeId = @DriveTypeId
			AND UsrPassengerCount > 0
			";
			
			// Set output parameters
			Set("AvgTicketPriceParameter", result);
			Set("SqlTextParameter", sqlText);
			
			return true;
		}

		#endregion

	}

	#endregion

}

