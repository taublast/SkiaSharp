using System;

namespace SkiaSharp;

public unsafe class SKMesh : SKObject, ISKSkipObjectRegistration
{
	internal SKMesh (IntPtr handle, bool owns)
		: base (handle, owns)
	{
	}

	protected override void DisposeNative () =>
		SkiaApi.sk_mesh_delete (Handle);

	public static SKMesh Make (
		SKMeshSpecification specification,
		SKMeshMode mode,
		SKMeshVertexBuffer vertexBuffer,
		int vertexCount,
		int vertexOffset,
		SKRect bounds,
		out string errors)
	{
		return Make (specification, mode, vertexBuffer, vertexCount, vertexOffset, null, null, bounds, out errors);
	}

	public static SKMesh Make (
		SKMeshSpecification specification,
		SKMeshMode mode,
		SKMeshVertexBuffer vertexBuffer,
		int vertexCount,
		int vertexOffset,
		SKData uniforms,
		SKRect bounds,
		out string errors)
	{
		return Make (specification, mode, vertexBuffer, vertexCount, vertexOffset, uniforms, null, bounds, out errors);
	}

	public static SKMesh Make (
		SKMeshSpecification specification,
		SKMeshMode mode,
		SKMeshVertexBuffer vertexBuffer,
		int vertexCount,
		int vertexOffset,
		SKData uniforms,
		ReadOnlySpan<SKRuntimeEffectChild> children,
		SKRect bounds,
		out string errors)
	{
		if (specification == null)
			throw new ArgumentNullException (nameof (specification));
		if (vertexBuffer == null)
			throw new ArgumentNullException (nameof (vertexBuffer));

		using var errorString = new SKString ();

		var childHandles = stackalloc IntPtr[children.Length];
		for (int i = 0; i < children.Length; i++)
			childHandles[i] = children[i].Value?.Handle ?? IntPtr.Zero;

		var mesh = GetObject (SkiaApi.sk_mesh_make (
			specification.Handle,
			mode,
			vertexBuffer.Handle,
			(IntPtr)vertexCount,
			(IntPtr)vertexOffset,
			uniforms?.Handle ?? IntPtr.Zero,
			(IntPtr)childHandles,
			(IntPtr)children.Length,
			(IntPtr)(&bounds),
			errorString.Handle));

		errors = errorString?.ToString ();
		if (errors?.Length == 0)
			errors = null;

		return mesh;
	}

	public static SKMesh MakeIndexed (
		SKMeshSpecification specification,
		SKMeshMode mode,
		SKMeshVertexBuffer vertexBuffer,
		int vertexCount,
		int vertexOffset,
		SKMeshIndexBuffer indexBuffer,
		int indexCount,
		int indexOffset,
		SKRect bounds,
		out string errors)
	{
		return MakeIndexed (specification, mode, vertexBuffer, vertexCount, vertexOffset, indexBuffer, indexCount, indexOffset, null, null, bounds, out errors);
	}

	public static SKMesh MakeIndexed (
		SKMeshSpecification specification,
		SKMeshMode mode,
		SKMeshVertexBuffer vertexBuffer,
		int vertexCount,
		int vertexOffset,
		SKMeshIndexBuffer indexBuffer,
		int indexCount,
		int indexOffset,
		SKData uniforms,
		SKRect bounds,
		out string errors)
	{
		return MakeIndexed (specification, mode, vertexBuffer, vertexCount, vertexOffset, indexBuffer, indexCount, indexOffset, uniforms, null, bounds, out errors);
	}

	public static SKMesh MakeIndexed (
		SKMeshSpecification specification,
		SKMeshMode mode,
		SKMeshVertexBuffer vertexBuffer,
		int vertexCount,
		int vertexOffset,
		SKMeshIndexBuffer indexBuffer,
		int indexCount,
		int indexOffset,
		SKData uniforms,
		ReadOnlySpan<SKRuntimeEffectChild> children,
		SKRect bounds,
		out string errors)
	{
		if (specification == null)
			throw new ArgumentNullException (nameof (specification));
		if (vertexBuffer == null)
			throw new ArgumentNullException (nameof (vertexBuffer));
		if (indexBuffer == null)
			throw new ArgumentNullException (nameof (indexBuffer));

		using var errorString = new SKString ();

		var childHandles = stackalloc IntPtr[children.Length];
		for (int i = 0; i < children.Length; i++)
			childHandles[i] = children[i].Value?.Handle ?? IntPtr.Zero;

		var mesh = GetObject (SkiaApi.sk_mesh_make_indexed (
			specification.Handle,
			mode,
			vertexBuffer.Handle,
			(IntPtr)vertexCount,
			(IntPtr)vertexOffset,
			indexBuffer.Handle,
			(IntPtr)indexCount,
			(IntPtr)indexOffset,
			uniforms?.Handle ?? IntPtr.Zero,
			(IntPtr)childHandles,
			(IntPtr)children.Length,
			(IntPtr)(&bounds),
			errorString.Handle));

		errors = errorString?.ToString ();
		if (errors?.Length == 0)
			errors = null;

		return mesh;
	}

	public bool IsValid => SkiaApi.sk_mesh_get_is_valid (Handle);

	internal static SKMesh GetObject (IntPtr handle) =>
		handle == IntPtr.Zero ? null : new SKMesh (handle, true);
}
