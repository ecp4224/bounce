Shader "Custom/CustomTrail" {
	Category{
		Tags{ "Queue"="Transparent" "RenderType"="Transparent"}
		Blend SrcAlpha OneMinusSrcAlpha
		ZWrite On
		ZTest Less
		SubShader {
			Pass{
			}
		}
	}
}
