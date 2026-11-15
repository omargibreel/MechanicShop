using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Domain.Common.Results
{
    public enum ErrorKind
    {
        Failure,
        Unexpected,
        Validation,
        Conflict,
        NotFound,
        Unauthorized,
        Forbidden
    }

    public readonly record struct Error
    {
        private Error(string code, string description, ErrorKind type)
        {
            Code = code;
            Description = description;
            Type = type;
        }

        public string Code { get; }
        public string Description { get; }
        public ErrorKind Type { get; }

        public static Error Failure(
            string code = nameof(Failure),
            string description = "General Failure.")
            => new Error(code, description, ErrorKind.Failure);

        public static Error Unexpected(
            string code = nameof(Unexpected),
            string description = "An unexpected error occurred.")
            => new Error(code, description, ErrorKind.Unexpected);

        public static Error Validation(
            string code = nameof(Validation),
            string description = "A validation error occurred.")
            => new Error(code, description, ErrorKind.Validation);

        public static Error Conflict(
            string code = nameof(Conflict),
            string description = "The operation conflicts with the current state.")
            => new Error(code, description, ErrorKind.Conflict);

        public static Error NotFound(
            string code = nameof(NotFound),
            string description = "The requested resource was not found.")
            => new Error(code, description, ErrorKind.NotFound);

        public static Error Unauthorized(
            string code = nameof(Unauthorized),
            string description = "Authentication is required.")
            => new Error(code, description, ErrorKind.Unauthorized);

        public static Error Forbidden(
            string code = nameof(Forbidden),
            string description = "You do not have permission to perform this operation.")
            => new Error(code, description, ErrorKind.Forbidden);
    }
}