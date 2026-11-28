using System;
using FMnkt3VQOJDMTskJSE;
using UnityEngine;
using VBysvQJCRNZTkKT8PW;

namespace Thread
{
	// Token: 0x02000003 RID: 3
	public class camera_movement : MonoBehaviour
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000450
		private void Update()
		{
			if (Input.GetMouseButtonDown(1))
			{
				this.HFoqlol6t = true;
			}
			if (Input.GetMouseButtonUp(1))
			{
				this.HFoqlol6t = false;
			}
			if (this.HFoqlol6t)
			{
				float y = base.transform.localEulerAngles.y + Input.GetAxis(yfXWvELOvL2o2L8Cui.EMFWjkef2v(0)) * this.mouseSensitivity;
				this.XxCVe0MnF += Input.GetAxis(yfXWvELOvL2o2L8Cui.EMFWjkef2v(18)) * this.mouseSensitivity;
				this.XxCVe0MnF = Mathf.Clamp(this.XxCVe0MnF, -90f, 90f);
				base.transform.localEulerAngles = new Vector3(-this.XxCVe0MnF, y, 0f);
			}
			Vector3 vector = this.atgW1m9UV();
			if (Input.GetKey(KeyCode.LeftShift))
			{
				this.icP60fQiN += Time.deltaTime;
				vector = vector * this.icP60fQiN * this.shiftAdd;
				vector.x = Mathf.Clamp(vector.x, -this.maxShift, this.maxShift);
				vector.y = Mathf.Clamp(vector.y, -this.maxShift, this.maxShift);
				vector.z = Mathf.Clamp(vector.z, -this.maxShift, this.maxShift);
				this.lREsh1xk5 = this.icP60fQiN * this.shiftAdd * Time.deltaTime;
				this.lREsh1xk5 = Mathf.Clamp(this.lREsh1xk5, -this.maxShift, this.maxShift);
			}
			else
			{
				this.icP60fQiN = Mathf.Clamp(this.icP60fQiN * 0.5f, 1f, 1000f);
				vector *= this.mainSpeed;
				this.lREsh1xk5 = this.mainSpeed * Time.deltaTime;
			}
			vector *= Time.deltaTime;
			Vector3 position = base.transform.position;
			base.transform.Translate(vector);
			position.x = base.transform.position.x;
			position.z = base.transform.position.z;
			if (Input.GetKey(KeyCode.Q))
			{
				position.y += -this.lREsh1xk5;
			}
			if (Input.GetKey(KeyCode.E))
			{
				position.y += this.lREsh1xk5;
			}
			base.transform.position = position;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000022C4 File Offset: 0x000006C4
		public bool amIRotating()
		{
			return this.HFoqlol6t;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000022CC File Offset: 0x000006CC
		private Vector3 atgW1m9UV()
		{
			Vector3 vector = default(Vector3);
			if (Input.GetKey(KeyCode.W))
			{
				vector += new Vector3(0f, 0f, 1f);
			}
			if (Input.GetKey(KeyCode.S))
			{
				vector += new Vector3(0f, 0f, -1f);
			}
			if (Input.GetKey(KeyCode.A))
			{
				vector += new Vector3(-1f, 0f, 0f);
			}
			if (Input.GetKey(KeyCode.D))
			{
				vector += new Vector3(1f, 0f, 0f);
			}
			return vector;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002380 File Offset: 0x00000780
		public camera_movement()
		{
			rDlxLn7aN7qFyA02Z7.fk5gsp1zw535o();
			this.mainSpeed = 100f;
			this.shiftAdd = 250f;
			this.maxShift = 1000f;
			this.camSens = 0.25f;
			this.ABxCQ08bj = new Vector3(255f, 255f, 255f);
			this.icP60fQiN = 1f;
			this.mouseSensitivity = 5f;
			base..ctor();
		}

		// Token: 0x04000001 RID: 1
		public float mainSpeed;

		// Token: 0x04000002 RID: 2
		public float shiftAdd;

		// Token: 0x04000003 RID: 3
		public float maxShift;

		// Token: 0x04000004 RID: 4
		public float camSens;

		// Token: 0x04000005 RID: 5
		private Vector3 ABxCQ08bj;

		// Token: 0x04000006 RID: 6
		private float icP60fQiN;

		// Token: 0x04000007 RID: 7
		private bool HFoqlol6t;

		// Token: 0x04000008 RID: 8
		private float lREsh1xk5;

		// Token: 0x04000009 RID: 9
		public float mouseSensitivity;

		// Token: 0x0400000A RID: 10
		private float XxCVe0MnF;
	}
}
