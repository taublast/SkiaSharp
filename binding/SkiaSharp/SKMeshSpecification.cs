using System;

namespace SkiaSharp;

public unsafe class SKMeshSpecification : SKObject, ISKNonVirtualReferenceCounted, ISKSkipObjectRegistration
{
	internal SKMeshSpecification (IntPtr handle, bool owns)
		: base (handle, owns)
	{
	}

	protected override void Dispose (bool disposing) =>
		base.Dispose (disposing);

	void ISKNonVirtualReferenceCounted.ReferenceNative () => SkiaApi.sk_meshspecification_ref (Handle);

	void ISKNonVirtualReferenceCounted.UnreferenceNative () => SkiaApi.sk_meshspecification_unref (Handle);

	public static SKMeshSpecification Make (
		ReadOnlySpan<SKMeshSpecificationAttribute> attributes,
		int vertexStride,
		ReadOnlySpan<SKMeshSpecificationVarying> varyings,
		string vertexShader,
		string fragmentShader,
		out string errors)
	{
		return Make (attributes, vertexStride, varyings, vertexShader, fragmentShader, null, SKAlphaType.Premul, out errors);
	}

	public static SKMeshSpecification Make (
		ReadOnlySpan<SKMeshSpecificationAttribute> attributes,
		int vertexStride,
		ReadOnlySpan<SKMeshSpecificationVarying> varyings,
		string vertexShader,
		string fragmentShader,
		SKColorSpace colorSpace,
		SKAlphaType alphaType,
		out string errors)
	{
		if (vertexShader == null)
			throw new ArgumentNullException (nameof (vertexShader));
		if (fragmentShader == null)
			throw new ArgumentNullException (nameof (fragmentShader));
		if (attributes.Length == 0)
			throw new ArgumentException ("At least one attribute is required.", nameof (attributes));

		using var vs = new SKString (vertexShader);
		using var fs = new SKString (fragmentShader);
		using var errorString = new SKString ();

		var nativeAttrs = stackalloc SKMeshSpecificationAttributeNative[attributes.Length];
		var pinnedAttrNames = new byte*[attributes.Length];
		var attrNamePins = new System.Buffers.MemoryHandle[attributes.Length];

		try
		{
			for (int i = 0; i < attributes.Length; i++)
			{
				var nameBytes = StringUtilities.GetEncodedText (attributes[i].Name ?? string.Empty, SKTextEncoding.Utf8, true);
				var pin = nameBytes.AsMemory ().Pin ();
				attrNamePins[i] = pin;
				pinnedAttrNames[i] = (byte*)pin.Pointer;

				nativeAttrs[i] = new SKMeshSpecificationAttributeNative
				{
					fType = attributes[i].Type,
					fOffset = (IntPtr)attributes[i].Offset,
					fName = pinnedAttrNames[i],
				};
			}

			var nativeVaryings = stackalloc SKMeshSpecificationVaryingNative[varyings.Length];
			var pinnedVaryingNames = new byte*[varyings.Length];
			var varyingNamePins = new System.Buffers.MemoryHandle[varyings.Length];

			try
			{
				for (int i = 0; i < varyings.Length; i++)
				{
					var nameBytes = StringUtilities.GetEncodedText (varyings[i].Name ?? string.Empty, SKTextEncoding.Utf8, true);
					var pin = nameBytes.AsMemory ().Pin ();
					varyingNamePins[i] = pin;
					pinnedVaryingNames[i] = (byte*)pin.Pointer;

					nativeVaryings[i] = new SKMeshSpecificationVaryingNative
					{
						fType = varyings[i].Type,
						fName = pinnedVaryingNames[i],
					};
				}

				var spec = GetObject (SkiaApi.sk_meshspecification_make (
					(IntPtr)nativeAttrs,
					(IntPtr)attributes.Length,
					(IntPtr)vertexStride,
					(IntPtr)nativeVaryings,
					(IntPtr)varyings.Length,
					vs.Handle,
					fs.Handle,
					colorSpace?.Handle ?? IntPtr.Zero,
					alphaType,
					errorString.Handle));

				errors = errorString?.ToString ();
				if (errors?.Length == 0)
					errors = null;

				return spec;
			}
			finally
			{
				for (int i = 0; i < varyings.Length; i++)
					varyingNamePins[i].Dispose ();
			}
		}
		finally
		{
			for (int i = 0; i < attributes.Length; i++)
				attrNamePins[i].Dispose ();
		}
	}

	public int Stride => (int)SkiaApi.sk_meshspecification_get_stride (Handle);

	public int UniformSize => (int)SkiaApi.sk_meshspecification_get_uniform_byte_size (Handle);

	internal static SKMeshSpecification GetObject (IntPtr handle) =>
		handle == IntPtr.Zero ? null : new SKMeshSpecification (handle, true);
}

public struct SKMeshSpecificationAttribute
{
	public SKMeshSpecificationAttributeType Type { get; set; }
	public int Offset { get; set; }
	public string Name { get; set; }

	public SKMeshSpecificationAttribute (SKMeshSpecificationAttributeType type, int offset, string name)
	{
		Type = type;
		Offset = offset;
		Name = name;
	}
}

public struct SKMeshSpecificationVarying
{
	public SKMeshSpecificationVaryingType Type { get; set; }
	public string Name { get; set; }

	public SKMeshSpecificationVarying (SKMeshSpecificationVaryingType type, string name)
	{
		Type = type;
		Name = name;
	}
}
